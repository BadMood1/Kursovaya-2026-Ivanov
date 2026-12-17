using System;using System.IO;using System.Linq;using System.Data;using System.Reflection;using System.Collections.Generic;using System.Windows.Forms;using Agency;
class PermissionTests
{
 static int passed;
 static void Check(bool yes,string name){if(!yes)throw new Exception("FAIL: "+name);Console.WriteLine("OK: "+name);passed++;}
 static void Denied(Action f,string name){bool no=false;try{f();}catch{no=true;}Check(no,name);}
 static object Field(object o,string n){return o.GetType().GetField(n,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(o);}
 static IEnumerable<Control> Children(Control c){foreach(Control x in c.Controls){yield return x;foreach(var y in Children(x))yield return y;}}
 static Button Button(Form c,string label){return Children(c).OfType<Button>().Single(b=>b.Text==label);}
 static DataRow Item(DataTable t,int id){return t.Rows.Cast<DataRow>().Single(r=>Convert.ToInt32(r["menu_item_id"])==id);}
 static void Save(Session s,int id,DataTable data,string before){PermissionService.Save(s,id,data,before);}
 static string Snapshot(string query){return string.Join(";",Db.Query(query).Rows.Cast<DataRow>().Select(r=>string.Join("|",r.ItemArray.Select(o=>o.ToString()).ToArray())).ToArray());}
 [STAThread] static void Main(string[] args)
 {
  try{
   Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
   var watcher=new Timer{Interval=100};watcher.Tick+=(a,b)=>{foreach(Form f in Application.OpenForms.Cast<Form>().ToArray())if(f.Text=="Проверка данных"){Console.WriteLine("UNEXPECTED DIALOG: "+string.Join(" ",Children(f).OfType<Label>().Select(x=>x.Text)));f.Close();}};watcher.Start();
   Db.PathName=args[0];Db.Initialize();
   var admin=Db.Login("user01","demo01");var manager=Db.Login("user02","demo02");var reader=Db.Login("user03","demo03");var designer=Db.Login("user04","demo04");
   string usersBefore=Snapshot("SELECT * FROM lr6_users ORDER BY user_id");string mapBefore=Snapshot("SELECT * FROM lr78_user_employee ORDER BY user_id");string adminBefore=Snapshot("SELECT * FROM lr6_permissions WHERE user_id=1 ORDER BY menu_item_id");
   Check(PermissionService.CanManage(admin),"Полный доступ позволяет управлять правами");
   foreach(var s in new[]{manager,reader,designer}){
    Check(!PermissionService.CanManage(s),"Ограниченный аккаунт не управляет правами: "+s.Login);
    Denied(()=>PermissionService.Users(s),"Список пользователей защищён: "+s.Login);
    Denied(()=>PermissionService.Read(s,1),"Чтение прав защищено: "+s.Login);
    Denied(()=>new PermissionsForm(s),"Окно прав защищено: "+s.Login);
   }
   Check(PermissionService.Users(admin).Rows.Count==3,"Выбираются только три существующих чужих аккаунта");
   Denied(()=>PermissionService.Read(admin,1),"Защита собственных прав");Denied(()=>PermissionService.Read(admin,99999),"Несуществующий пользователь отклонён");
   var original=PermissionService.Read(admin,3);var changes=original.Copy();string before=PermissionService.Signature(original);
   Check(original.Rows.Count==39,"Выведены все 39 конечных пунктов меню");
   Item(changes,20)["r"]=true;Item(changes,20)["w"]=true;Item(changes,20)["e"]=false;Item(changes,20)["d"]=false;
   Denied(()=>Save(reader,3,changes,before),"Нельзя обойти проверку через прямой вызов Save");
   Save(admin,3,changes,before);Check(reader.Can(20,"r")&&reader.Can(20,"w")&&!reader.Can(20,"d"),"Выдача отдельных разрешений сохранена");
   var v=new Dictionary<string,object>{{"bank_name","Банк проверки прав"}};reader.Save(Catalog.Get(20),v,null);
   object bid=Db.Scalar("SELECT bank_id FROM bank WHERE bank_name='Банк проверки прав'");Check(bid!=null,"Выданное W действительно позволяет добавить запись");
   var bank=Db.Query("SELECT * FROM bank WHERE bank_id=@p0",bid).Rows[0];Denied(()=>reader.Delete(Catalog.Get(20),bank),"Не выданное D действительно запрещает удаление");admin.Delete(Catalog.Get(20),bank);
   var granted=PermissionService.Read(admin,3);var revoked=granted.Copy();foreach(string flag in new[]{"r","w","e","d"})Item(revoked,20)[flag]=false;
   Save(admin,3,revoked,PermissionService.Signature(granted));Check(!reader.Can(20,"r"),"Отзыв прав применяется к существующему сеансу");Denied(()=>reader.Read(Catalog.Get(20)),"После отзыва чтение отклоняется");
   Denied(()=>Save(admin,3,granted,PermissionService.Signature(granted)),"Устаревшее окно не затирает новые разрешения");
   var current=PermissionService.Read(admin,3);var invalid=current.Copy();Item(invalid,20)["w"]=true;Denied(()=>Save(admin,3,invalid,PermissionService.Signature(current)),"Запись без просмотра запрещена");
   Check(PermissionService.Signature(PermissionService.Read(admin,3))==PermissionService.Signature(current),"Ошибка не оставляет частично изменённых прав");
   var bad=current.Copy();bad.Rows.RemoveAt(0);Denied(()=>Save(admin,3,bad,PermissionService.Signature(current)),"Неполный набор пунктов отклонён");
   bad=current.Copy();bad.Rows[1]["menu_item_id"]=bad.Rows[0]["menu_item_id"];Denied(()=>Save(admin,3,bad,PermissionService.Signature(current)),"Дубли и подмена пункта отклонены");
   bad=current.Copy();Item(bad,50)["r"]=true;Item(bad,50)["w"]=true;Denied(()=>Save(admin,3,bad,PermissionService.Signature(current)),"Документу нельзя выдать бессмысленный W");
   Save(admin,3,original,PermissionService.Signature(current));
   // Real forms: select, click checkboxes, commit, undo, and re-open.
   using(var main=new MainForm(admin)){main.Show();Application.DoEvents();Check(Children(main).OfType<Button>().Any(b=>b.Text=="Права пользователей"&&b.Visible),"Кнопка видна пользователю с полным доступом");main.Hide();}
   admin=Db.Login("user01","demo01");
   using(var main=new MainForm(reader)){main.Show();Application.DoEvents();Check(!Children(main).OfType<Button>().Any(b=>b.Text=="Права пользователей"),"У ограниченного пользователя кнопки нет");main.Hide();}
   reader=Db.Login("user03","demo03");
   using(var f=new PermissionsForm(admin)){
    f.Show();Application.DoEvents();
    var combo=(ComboBox)Field(f,"users");var grid=(DataGridView)Field(f,"grid");
    var users=PermissionService.Users(admin);
    Check(combo.Items.Count==3,"GUI: только существующие чужие пользователи");
    int firstId=Convert.ToInt32(users.Rows[0]["user_id"]);
    string firstRights=PermissionService.Signature(PermissionService.Read(admin,firstId));
    Check(combo.SelectedIndex==0&&Convert.ToInt32(combo.SelectedValue)==firstId&&grid.DataSource is DataTable&&
        PermissionService.Signature((DataTable)grid.DataSource)==firstRights,
        "GUI: права первого пользователя загружены сразу после открытия");
    combo.SelectedValue=3L;Application.DoEvents();
    Check(Convert.ToInt32(combo.SelectedValue)==3&&grid.DataSource is DataTable&&
        PermissionService.Signature((DataTable)grid.DataSource)==PermissionService.Signature(PermissionService.Read(admin,3)),
        "GUI: при переключении загружены права выбранного пользователя");
    Check(grid.Rows.Count==39,"GUI: все пункты меню отображены");
    var bankRow=grid.Rows.Cast<DataGridViewRow>().Single(r=>Convert.ToInt32(((DataRowView)r.DataBoundItem)["menu_item_id"])==20);
    bankRow.Cells["w"].Value=true;grid.EndEdit();Application.DoEvents();Check(Convert.ToBoolean(bankRow.Cells["r"].Value),"GUI: W автоматически включает просмотр");Check(!combo.Enabled,"GUI: выбор аккаунта заблокирован до сохранения изменений");
    Button(f,"Сохранить").PerformClick();Application.DoEvents();Check(reader.Can(20,"r")&&reader.Can(20,"w"),"GUI: сохранение выдаёт права в БД");Check(combo.Enabled,"GUI: после сохранения снова можно выбрать аккаунт");
    Check(PermissionService.Signature(PermissionService.Read(admin,firstId))==firstRights,
        "GUI: сохранение после переключения не меняет права предыдущего пользователя");
    Button(f,"Снять всё").PerformClick();Application.DoEvents();Button(f,"Отменить изменения").PerformClick();Application.DoEvents();Check(reader.Can(20,"w"),"GUI: отмена не меняет сохранённые права");
    Button(f,"Только просмотр").PerformClick();Button(f,"Сохранить").PerformClick();Application.DoEvents();Check(!reader.Can(20,"w")&&reader.Can(20,"r"),"GUI: массовая выдача только просмотра");
    grid=(DataGridView)Field(f,"grid");var doc=grid.Rows.Cast<DataGridViewRow>().Single(r=>Convert.ToInt32(((DataRowView)r.DataBoundItem)["menu_item_id"])==50);Check(doc.Cells["w"].ReadOnly&&doc.Cells["e"].ReadOnly&&doc.Cells["d"].ReadOnly,"GUI: у документов отключены W/E/D");
    Button(f,"Отметить всё").PerformClick();Button(f,"Сохранить").PerformClick();Application.DoEvents();Check(PermissionService.CanManage(reader),"Полный неограниченный аккаунт тоже может управлять правами");
    Button(f,"Снять всё").PerformClick();Button(f,"Сохранить").PerformClick();Application.DoEvents();Check(!PermissionService.CanManage(reader)&&!reader.Can(20,"r"),"GUI: массовый отзыв сохраняется");
    combo.SelectedIndex=-1;Application.DoEvents();
    Check(grid.Rows.Count==0&&!Button(f,"Сохранить").Enabled,"GUI: без выбора таблица пуста и сохранение отключено");
    combo.SelectedIndex=0;
    combo.DataSource=users.Clone();Application.DoEvents();
    Check(grid.Rows.Count==0&&!Button(f,"Сохранить").Enabled,"GUI: пустой список очищает таблицу и отключает сохранение");
    f.Close();
   }
   var latest=PermissionService.Read(admin,3);Save(admin,3,original,PermissionService.Signature(latest));
   var lost=new Session(1,"user01");var saved=Db.Query("SELECT * FROM lr6_permissions WHERE user_id=1 AND menu_item_id=20").Rows[0];Db.Exec("UPDATE lr6_permissions SET w=0 WHERE user_id=1 AND menu_item_id=20");
   Denied(()=>Save(lost,3,original,PermissionService.Signature(original)),"Отозванный полный доступ повторно проверяется при сохранении");Db.Exec("UPDATE lr6_permissions SET w=@p0 WHERE user_id=1 AND menu_item_id=20",saved["w"]);
   Check(Snapshot("SELECT * FROM lr6_users ORDER BY user_id")==usersBefore,"Учётные записи и пароли не изменены");Check(Snapshot("SELECT * FROM lr78_user_employee ORDER BY user_id")==mapBefore,"Закрепления сотрудников не изменены");Check(Snapshot("SELECT * FROM lr6_permissions WHERE user_id=1 ORDER BY menu_item_id")==adminBefore,"Права полного пользователя сохранены");
   Check(Db.Scalar("PRAGMA integrity_check").ToString()=="ok"&&Db.Query("PRAGMA foreign_key_check").Rows.Count==0,"Целостность БД после настройки прав");
   Console.WriteLine("ИТОГО: "+passed+" проверок управления правами пройдено.");
  }catch(Exception e){Console.Error.WriteLine(e);Environment.Exit(1);}
 }
}
