using System;using System.Linq;using System.Data;using System.IO;using System.Collections.Generic;using System.Reflection;using Agency;
class Tests {
 static int passed=0;static void Check(bool ok,string name){if(!ok)throw new Exception("FAIL: "+name);Console.WriteLine("OK: "+name);passed++;}
 static void Denied(Action f,string name){bool denied=false;try{f();}catch{denied=true;}Check(denied,name);}
 static void CheckPhoneStorage(Session admin, TableDef client, DataRow template)
 {
     var values = client.Fields.Where(f => !f.Auto).ToDictionary(f => f.Name, f => template[f.Name]);
     values["organization_name"] = "Проверка формата телефона";
     values["director_name"] = "Иванов Иван";
     values["contact_name"] = "Петров Пётр";
     values["tax_id"] = DBNull.Value;
     values["account_no"] = DBNull.Value;
     values["director_phone"] = "712948494 00";
     values["contact_phone"] = "+7 (913) 123-45-67";
     admin.Save(client, values, null);
     var row = Db.Query("SELECT * FROM client WHERE organization_name=@p0", values["organization_name"]).Rows[0];
     object id = row["client_id"];
     Check((string)row["director_phone"] == "+71294849400" && (string)row["contact_phone"] == "+79131234567",
         "При добавлении оба телефона приводятся к виду + и цифры");

     values["director_name"] = "Иванов Иван2";
     Denied(() => admin.Save(client, values, row), "Цифры в ФИО руководителя отклоняются при сохранении");
     values["director_name"] = row["director_name"];
     values["contact_name"] = "Петров Пётр2";
     Denied(() => admin.Save(client, values, row), "Цифры в ФИО ответственного лица отклоняются при сохранении");
     values["contact_name"] = row["contact_name"];

     values["director_phone"] = "8 (913) 321-45-67";
     values["contact_phone"] = "913 123 45 67";
     admin.Save(client, values, row);
     row = Db.Query("SELECT * FROM client WHERE client_id=@p0", id).Rows[0];
     Check((string)row["director_phone"] == "+79133214567" && (string)row["contact_phone"] == "+79131234567",
         "При редактировании российские телефоны сохраняются с +7");

     values["director_phone"] = "+84 913 123 456";
     values["contact_phone"] = "123";
     Denied(() => admin.Save(client, values, row), "Короткий телефон отклоняется до записи");
     values["contact_phone"] = "+7 (913) 123-45-6x";
     Denied(() => admin.Save(client, values, row), "Буквы в телефоне отклоняются до нормализации");
     values["contact_phone"] = row["contact_phone"];
     admin.Save(client, values, row);
     row = Db.Query("SELECT * FROM client WHERE client_id=@p0", id).Rows[0];
     Check((string)row["director_phone"] == "+84913123456", "Явно указанный международный код сохраняется");

     Db.Exec("UPDATE client SET director_phone=@p0, contact_phone=@p1 WHERE client_id=@p2",
         "123", "+7-913-123-4567", id);
     row = Db.Query("SELECT * FROM client WHERE client_id=@p0", id).Rows[0];
     values = client.Fields.Where(f => !f.Auto).ToDictionary(f => f.Name, f => row[f.Name]);
     values["organization_name"] = "Изменение без правки телефона";
     admin.Save(client, values, row);
     row = Db.Query("SELECT * FROM client WHERE client_id=@p0", id).Rows[0];
     Check((string)row["director_phone"] == "123" && (string)row["contact_phone"] == "+7-913-123-4567",
         "Старые телефоны сохраняются при изменении другого поля");
     admin.Delete(client, row);
 }
 static void CheckDesignRows(Session viewer, DataTable result)
 {
     var source = Db.Query("SELECT w.*,c.contract_no,c.responsible_id,i.billboard_no " +
         "FROM design_work w JOIN contract_item i USING(item_id) JOIN customer_contract c USING(contract_id)");
     var expected = source.Rows.Cast<DataRow>().Where(work => work.IsNull("completed_on") &&
         (!viewer.Employee.HasValue || viewer.Employee == Convert.ToInt64(work["responsible_id"]) ||
          viewer.Employee == Convert.ToInt64(work["designer_id"])))
         .GroupBy(work => Tuple.Create((string)work["contract_no"], (string)work["billboard_no"]))
         .ToDictionary(g => g.Key, g => g.ToArray());
     Check(result.Rows.Count > 0 && result.Rows.Count == expected.Count &&
         result.Rows.Cast<DataRow>().All(row =>
         {
             DataRow[] works;
             return expected.TryGetValue(Tuple.Create((string)row[0], (string)row[1]), out works) &&
                 Convert.ToInt32(row[2]) == works.Length &&
                 Convert.ToDecimal(row[3]) == works.Sum(work => Convert.ToDecimal(work["estimated_hours"])) &&
                 Convert.ToDecimal(row[4]) == works.Sum(work => Convert.ToDecimal(work["work_cost"])) / 100m;
         }), "Незавершённый дизайн: состав групп, количество, часы и стоимость для " + viewer.Login);
 }
 static void SetTestRead(Session viewer, int menu, bool enabled)
 {
     Db.Exec("INSERT INTO lr6_permissions(user_id,menu_item_id,r,w,e,d) VALUES(@p0,@p1,@p2,0,0,0) " +
         "ON CONFLICT(user_id,menu_item_id) DO UPDATE SET r=excluded.r", viewer.UserId, menu, enabled ? 1 : 0);
 }
 static void RestoreTestRead(Session viewer, int menu, object original)
 {
     if (original == null)
         Db.Exec("DELETE FROM lr6_permissions WHERE user_id=@p0 AND menu_item_id=@p1", viewer.UserId, menu);
     else
         SetTestRead(viewer, menu, Convert.ToBoolean(original));
 }
 static void CheckDesignPermissions(Session admin, Session manager, Session designer)
 {
     var day = new DateTime(2026, 12, 1);
     Func<Session, DataTable> run = viewer => Reports.Run(viewer, 56, day, day);
     object managerRead = Db.Scalar("SELECT r FROM lr6_permissions WHERE user_id=@p0 AND menu_item_id=5", manager.UserId);
     object designerReport = Db.Scalar("SELECT r FROM lr6_permissions WHERE user_id=@p0 AND menu_item_id=56", designer.UserId);
     var own = Db.Query("SELECT w.* FROM design_work w JOIN contract_item i USING(item_id) " +
         "JOIN customer_contract c USING(contract_id) WHERE w.designer_id=@p0 AND w.completed_on IS NULL " +
         "AND c.responsible_id<>@p0 LIMIT 1", designer.Employee.Value).Rows[0];
     const string foreignWork = "Проверка отбора до группировки: чужая работа";
     const string completedWork = "Проверка отбора до группировки: завершённая работа";
     try
     {
         Db.Exec("INSERT INTO design_work(item_id,work_name,designer_id,estimated_hours,work_cost) " +
             "VALUES(@p0,@p1,@p2,71,34567)", own["item_id"], foreignWork, manager.Employee.Value);
         Db.Exec("INSERT INTO design_work(item_id,work_name,designer_id,estimated_hours,work_cost,completed_on) " +
             "VALUES(@p0,@p1,@p2,53,23456,'2026-12-01')", own["item_id"], completedWork, designer.Employee.Value);
         CheckDesignRows(admin, run(admin));

         SetTestRead(manager, 5, true);
         var withOperation = run(manager);
         CheckDesignRows(manager, withOperation);
         SetTestRead(manager, 5, false);
         var withoutOperation = run(manager);
         Check(withOperation.Rows.Count == withoutOperation.Rows.Count &&
             withOperation.Rows.Cast<DataRow>().Zip(withoutOperation.Rows.Cast<DataRow>(),
                 (a, b) => a.ItemArray.SequenceEqual(b.ItemArray)).All(equal => equal),
             "Право просмотра операции не меняет ни строки, ни суммы документа");

         SetTestRead(designer, 56, false);
         Denied(() => run(designer), "Просмотр операции не открывает документ без собственного разрешения");
         SetTestRead(designer, 56, true);
         CheckDesignRows(designer, run(designer));

         var work = Catalog.Get(5);
         var editValues = work.Fields.Where(f => !f.Auto).ToDictionary(f => f.Name, f => own[f.Name]);
         Denied(() => manager.Save(work, editValues, own), "Просмотр документа не даёт разрешения изменить работу");
     }
     finally
     {
         RestoreTestRead(manager, 5, managerRead);
         RestoreTestRead(designer, 56, designerReport);
         Db.Exec("DELETE FROM design_work WHERE work_name IN (@p0,@p1)", foreignWork, completedWork);
     }
 }
 public static void Main(string[] args){try{Db.PathName=args[0];Db.Initialize();var admin=Db.Login("user01","demo01");var manager=Db.Login("user02","demo02");var reader=Db.Login("user03","demo03");var designer=Db.Login("user04","demo04");
 Denied(()=>Db.Login("user01","wrong"),"Неверный пароль отклонён");Denied(()=>Db.Login("' OR 1=1 --","demo01"),"SQL-инъекция в логине отклонена");Check(Convert.ToInt32(Db.Scalar("SELECT count(*) FROM lr78_password_params"))==4,"Хеши мигрированы в PBKDF2-SHA256");
 for(int i=1;i<=4;i++)Check(Db.Login("user0"+i,"demo0"+i).UserId==i,"Повторный вход user0"+i);
 foreach(var t in Catalog.Tables){Check(admin.Read(t).Rows.Count>0,"Чтение "+t.Name);foreach(var f in t.Fields.Where(f=>f.Ref!=""))Check(admin.Lookup(f).Rows.Count>0,"Справочник "+t.Name+"."+f.Name);}
 foreach(var row in manager.Read(Catalog.Get(1)).Select())Check(Convert.ToInt64(row["manager_id"])==1,"Фильтр клиентов менеджера");foreach(var row in designer.Read(Catalog.Get(5)).Select())Check(Convert.ToInt64(row["designer_id"])==11,"Фильтр работ дизайнера");
 Check(designer.Lookup(Catalog.Get(5).Fields.First(f=>f.Name=="item_id")).Rows.Count>0,"Названия позиций доступны дизайнеру");Check(Reports.Run(manager,56,new DateTime(2026,1,1),new DateTime(2026,12,31)).Rows.Count>0,"Менеджер видит дизайн своих договоров");
 CheckDesignPermissions(admin, manager, designer);
 Denied(()=>reader.Read(Catalog.Get(7)),"Запрещено чтение сотрудников user03");Denied(()=>designer.Read(Catalog.Get(1)),"Запрещено чтение клиентов user04");
 var bank=Catalog.Get(20);var v=new Dictionary<string,object>{{"bank_name","Тестовый банк ЛР7"}};admin.Save(bank,v,null);var r=admin.Read(bank).Select("bank_name='Тестовый банк ЛР7'")[0];Check(r!=null,"Добавление банка");v["bank_name"]="Тестовый банк изменён";admin.Save(bank,v,r);r=admin.Read(bank).Select("bank_name='Тестовый банк изменён'")[0];Check(r!=null,"Изменение банка");admin.Delete(bank,r);Check(admin.Read(bank).Select("bank_name='Тестовый банк изменён'").Length==0,"Удаление банка");Denied(()=>reader.Save(bank,v,null),"Запрещено добавление без W");Denied(()=>manager.Delete(Catalog.Get(1),manager.Read(Catalog.Get(1)).Rows[0]),"Запрещено удаление без D");
 Denied(()=>admin.Save(bank,new Dictionary<string,object>{{"bank_name",""}},null),"Обязательное поле");Denied(()=>admin.Delete(Catalog.Get(24),admin.Read(Catalog.Get(24)).Rows[0]),"FOREIGN KEY препятствует удалению используемой улицы");
 var client=Catalog.Get(1);var cr=admin.Read(client).Rows[0];var cv=client.Fields.Where(f=>!f.Auto).ToDictionary(f=>f.Name,f=>cr[f.Name]);cv["tax_id"]="123";Denied(()=>admin.Save(client,cv,cr),"Неверный ИНН");
 CheckPhoneStorage(admin, client, cr);
 var employee=Catalog.Get(7);var er=admin.Read(employee).Rows[0];var ev=employee.Fields.Where(f=>!f.Auto).ToDictionary(f=>f.Name,f=>er[f.Name]);
 ev["full_name"]="Петров Иван2";Denied(()=>admin.Save(employee,ev,er),"Цифры в ФИО сотрудника отклоняются при сохранении");
 var item=Catalog.Get(11);var ir=admin.Read(item).Rows[0];var iv=item.Fields.Where(f=>!f.Auto).ToDictionary(f=>f.Name,f=>ir[f.Name]);Denied(()=>admin.Save(item,iv,null),"Триггер запрещает пересечение аренды");
 var work=Catalog.Get(5);var wr=admin.Read(work).Rows[0];var wv=work.Fields.Where(f=>!f.Auto).ToDictionary(f=>f.Name,f=>wr[f.Name]);wv["work_name"]="Тестовая работа ЛР7";wv["work_cost"]=12345L;admin.Save(work,wv,null);var added=admin.Read(work).Select("work_name='Тестовая работа ЛР7'")[0];admin.Delete(work,added);Check(Convert.ToInt32(Db.Scalar("SELECT count(*) FROM lr6_design_audit WHERE work_id=@p0",added["work_id"]))>=2,"Аудит сохраняется после удаления работы");
 for(int id=50;id<=56;id++){var dt=Reports.Run(admin,id,new DateTime(2026,id==53?12:1,1),new DateTime(2026,12,31));Check(dt.Columns.Count>0,"Документ "+id);Reports.Csv(dt,Path.Combine(Path.GetDirectoryName(Db.PathName),"report"+id+".csv"));Reports.Xlsx(dt,Path.Combine(Path.GetDirectoryName(Db.PathName),"report"+id+".xlsx"));}
 Denied(()=>Reports.Run(designer,50,DateTime.Today,DateTime.Today),"Экспорт/документ без права чтения запрещён");Db.SetPassword(3,"NewDemo03!");Check(Db.Login("user03","NewDemo03!").UserId==3,"Смена пароля");Denied(()=>Db.Login("user03","demo03"),"Старый пароль не действует");
 foreach(DataRow m in Db.Query("SELECT dll_name,function_name FROM lr6_menu WHERE dll_name IS NOT NULL").Rows){var a=Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,m["dll_name"].ToString()));Check(a.GetType("Agency.Modules.Entries").GetMethod(m["function_name"].ToString())!=null,"Модуль: "+m["function_name"]);}
 Check(Db.Scalar("PRAGMA integrity_check").ToString()=="ok","Целостность БД");Check(Db.Query("PRAGMA foreign_key_check").Rows.Count==0,"Все внешние ключи корректны");admin.Active=false;Denied(()=>admin.Read(bank),"После выхода сессия недействительна");Console.WriteLine("ИТОГО: "+passed+" проверок пройдено.");}catch(Exception e){Console.Error.WriteLine(e);Environment.Exit(1);}}
}
