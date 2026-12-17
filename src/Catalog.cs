using System;
namespace Agency
{
/// <summary>Компонент Catalog информационной системы рекламного агентства.</summary>
public static class Catalog
{
    public static TableDef[] Tables = new TableDef[] {
        new TableDef(
            1, "client", "Клиенты",
            new FieldDef[] {
                new FieldDef("client_id", "Клиент", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("organization_name", "Название организации", "TEXT", true, 0, false, "", "",
                             300),
                new FieldDef("legal_form_id", "Организационно-правовая форма", "INTEGER", true, 0, false,
                             "legal_form", "legal_form_id", 0),
                new FieldDef("street_id", "Улица", "INTEGER", true, 0, false, "street", "street_id", 0),
                new FieldDef("legal_address_details", "Дополнительная часть юридического адреса", "TEXT",
                             true, 0, false, "", "", 300),
                new FieldDef("director_name", "ФИО руководителя", "TEXT", true, 0, false, "", "", 200)
                    { TextFormat = FieldTextFormat.PersonName },
                new FieldDef("director_phone", "Телефон руководителя", "TEXT", true, 0, false, "", "", 32)
                    { TextFormat = FieldTextFormat.Phone },
                new FieldDef("contact_name", "ФИО ответственного лица", "TEXT", true, 0, false, "", "", 200)
                    { TextFormat = FieldTextFormat.PersonName },
                new FieldDef("contact_phone", "Телефон ответственного лица", "TEXT", true, 0, false, "", "",
                             32) { TextFormat = FieldTextFormat.Phone },
                new FieldDef("bank_id", "Банк", "INTEGER", false, 0, false, "bank", "bank_id", 0),
                new FieldDef("account_no", "Номер счёта", "TEXT", false, 0, false, "", "", 34)
                    { TextFormat = FieldTextFormat.BankAccount },
                new FieldDef("tax_id", "ИНН", "TEXT", false, 0, false, "", "", 12),
                new FieldDef("status_id", "Статус клиента", "INTEGER", true, 0, false, "client_status",
                             "status_id", 0),
                new FieldDef("manager_id", "Менеджер", "INTEGER", true, 0, false, "employee", "employee_id",
                             0),
            }),
        new TableDef(
            2, "contact_history", "Контакты",
            new FieldDef[] {
                new FieldDef("contact_id", "Контакта", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("client_id", "Клиент", "INTEGER", true, 0, false, "client", "client_id", 0),
                new FieldDef("manager_id", "Менеджер", "INTEGER", true, 0, false, "employee", "employee_id",
                             0),
                new FieldDef("contact_date", "Дата контакта", "TEXT", true, 0, false, "", "", 0),
                new FieldDef("result_id", "Результат контакта", "INTEGER", true, 0, false, "contact_result",
                             "result_id", 0),
                new FieldDef("appointment_at", "Дата и время предполагаемого заключения договора", "TEXT",
                             false, 0, false, "", "", 0),
            }),
        new TableDef(
            3, "customer_contract", "Договоры",
            new FieldDef[] {
                new FieldDef("contract_id", "Договор", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("contract_no", "Номер договора", "TEXT", true, 0, false, "", "", 50),
                new FieldDef("signed_on", "Дата подписания", "TEXT", true, 0, false, "", "", 0),
                new FieldDef("client_id", "Клиент", "INTEGER", true, 0, false, "client", "client_id", 0),
                new FieldDef("responsible_id", "Ответственный сотрудник", "INTEGER", true, 0, false,
                             "employee", "employee_id", 0),
                new FieldDef("total_cost", "Общая стоимость договора (коп.)", "INTEGER", true, 0, false, "",
                             "", 0),
                new FieldDef("payment_type_id", "Вид оплаты", "INTEGER", true, 0, false, "payment_type",
                             "payment_type_id", 0),
                new FieldDef("additional_terms", "Дополнительные условия", "TEXT", false, 0, false, "", "",
                             0),
            }),
        new TableDef(
            4, "billboard", "Рекламные щиты",
            new FieldDef[] {
                new FieldDef("registration_no", "Регистрационный номер щита", "TEXT", true, 1, false, "",
                             "", 30),
                new FieldDef("type_id", "Тип щита", "INTEGER", true, 0, false, "billboard_type", "type_id",
                             0),
                new FieldDef("district_id", "Район", "INTEGER", true, 0, false, "district", "district_id", 0),
                new FieldDef("street_id", "Улица", "INTEGER", true, 0, false, "street", "street_id", 0),
                new FieldDef("address_details", "Дополнительная часть адреса расположения", "TEXT", true, 0,
                             false, "", "", 300),
                new FieldDef("location_description", "Описание местоположения", "TEXT", true, 0, false, "",
                             "", 0),
                new FieldDef("usable_area", "Полезная площадь", "REAL", true, 0, false, "", "", 0),
                new FieldDef("state_id", "Состояние щита", "INTEGER", true, 0, false, "billboard_state",
                             "state_id", 0),
                new FieldDef("owner_contract_id", "Договор с владельцем", "INTEGER", true, 0, false,
                             "owner_contract", "owner_contract_id", 0),
            }),
        new TableDef(
            5, "design_work", "Работы по дизайну",
            new FieldDef[] {
                new FieldDef("work_id", "Работы по дизайну", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("item_id", "Позиция договора", "INTEGER", true, 0, false, "contract_item",
                             "item_id", 0),
                new FieldDef("work_name", "Наименование работы", "TEXT", true, 0, false, "", "", 300),
                new FieldDef("designer_id", "Дизайнер", "INTEGER", true, 0, false, "employee", "employee_id",
                             0),
                new FieldDef("estimated_hours", "Оценка времени выполнения", "REAL", true, 0, false, "", "",
                             0),
                new FieldDef("work_cost", "Стоимость работы (коп.)", "INTEGER", true, 0, false, "", "", 0),
                new FieldDef("completed_on", "Дата завершения работы", "TEXT", false, 0, false, "", "", 0),
            }),
        new TableDef(
            6, "payment", "Платежи",
            new FieldDef[] {
                new FieldDef("payment_id", "Платежа", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("contract_id", "Договор", "INTEGER", true, 0, false, "customer_contract",
                             "contract_id", 0),
                new FieldDef("due_on", "Плановая дата платежа", "TEXT", true, 0, false, "", "", 0),
                new FieldDef("planned_amount", "Плановая сумма (коп.)", "INTEGER", true, 0, false, "", "", 0),
                new FieldDef("paid_on", "Дата полной оплаты", "TEXT", false, 0, false, "", "", 0),
                new FieldDef("paid_amount", "Фактическая сумма (коп.)", "INTEGER", true, 0, false, "", "", 0),
            }),
        new TableDef(
            7, "employee", "Сотрудники",
            new FieldDef[] {
                new FieldDef("employee_id", "Сотрудник", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("full_name", "ФИО сотрудника", "TEXT", true, 0, false, "", "", 200)
                    { TextFormat = FieldTextFormat.PersonName },
                new FieldDef("gender", "Пол", "TEXT", true, 0, false, "", "", 20),
                new FieldDef("birth_date", "Дата рождения", "TEXT", true, 0, false, "", "", 0),
                new FieldDef("street_id", "Улица", "INTEGER", true, 0, false, "street", "street_id", 0),
                new FieldDef("address_details", "Дополнительная часть адреса проживания", "TEXT", true, 0,
                             false, "", "", 300),
                new FieldDef("experience_months", "Трудовой стаж", "INTEGER", true, 0, false, "", "", 0),
                new FieldDef("profession_id", "Профессия", "INTEGER", false, 0, false, "profession",
                             "profession_id", 0),
                new FieldDef("specialty_id", "Специальность", "INTEGER", false, 0, false, "specialty",
                             "specialty_id", 0),
                new FieldDef("qualification_id", "Квалификация", "INTEGER", false, 0, false, "qualification",
                             "qualification_id", 0),
            }),
        new TableDef(8, "personnel_event", "Кадровые события",
                     new FieldDef[] {
                         new FieldDef("event_id", "Кадрового события", "INTEGER", true, 1, true, "", "", 0),
                         new FieldDef("employee_id", "Сотрудник", "INTEGER", true, 0, false, "employee",
                                      "employee_id", 0),
                         new FieldDef("event_type_id", "Вид кадрового мероприятия", "INTEGER", true, 0, false,
                                      "personnel_event_type", "event_type_id", 0),
                         new FieldDef("event_date", "Дата мероприятия", "TEXT", true, 0, false, "", "", 0),
                         new FieldDef("workplace", "Место работы", "TEXT", true, 0, false, "", "", 300),
                         new FieldDef("position_id", "Должность", "INTEGER", false, 0, false, "job_position",
                                      "position_id", 0),
                         new FieldDef("department_id", "Подразделение", "INTEGER", false, 0, false,
                                      "department", "department_id", 0),
                         new FieldDef("document_type_id", "Вид документа", "INTEGER", true, 0, false,
                                      "document_type", "document_type_id", 0),
                         new FieldDef("basis_document_date", "Дата документа-основания", "TEXT", true, 0,
                                      false, "", "", 0),
                         new FieldDef("basis_document_no", "Номер документа-основания", "TEXT", true, 0,
                                      false, "", "", 50),
                         new FieldDef("dismissal_reason", "Причина прекращения трудового договора", "TEXT",
                                      false, 0, false, "", "", 0),
                     }),
        new TableDef(
            9, "owner_contract", "Договоры с владельцами",
            new FieldDef[] {
                new FieldDef("owner_contract_id", "Договор с владельцем", "INTEGER", true, 1, true, "", "",
                             0),
                new FieldDef("document_uri", "Ссылка на файл договора", "TEXT", true, 0, false, "", "", 0),
                new FieldDef("owner_id", "Владелец", "INTEGER", true, 0, false, "site_owner", "owner_id", 0),
                new FieldDef("valid_from", "Дата начала действия", "TEXT", true, 0, false, "", "", 0),
                new FieldDef("valid_to", "Дата окончания действия", "TEXT", true, 0, false, "", "", 0),
            }),
        new TableDef(
            10, "manager_district", "Закрепление менеджеров",
            new FieldDef[] {
                new FieldDef("manager_id", "Менеджер", "INTEGER", true, 1, false, "employee", "employee_id",
                             0),
                new FieldDef("district_id", "Район", "INTEGER", true, 2, false, "district", "district_id", 0),
            }),
        new TableDef(
            11, "contract_item", "Позиции договоров",
            new FieldDef[] {
                new FieldDef("item_id", "Позиция договора", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("contract_id", "Договор", "INTEGER", true, 0, false, "customer_contract",
                             "contract_id", 0),
                new FieldDef("billboard_no", "Регистрационный номер щита", "TEXT", true, 0, false, "billboard", "registration_no",
                             30),
                new FieldDef("rent_from", "Дата начала аренды", "TEXT", true, 0, false, "", "", 0),
                new FieldDef("rent_to", "Дата окончания аренды", "TEXT", true, 0, false, "", "", 0),
                new FieldDef("rental_cost", "Стоимость аренды щита (коп.)", "INTEGER", true, 0, false, "", "",
                             0),
                new FieldDef("manufacturing_cost", "Стоимость изготовления рекламы (коп.)", "INTEGER", true,
                             0, false, "", "", 0),
                new FieldDef("photo_uri", "Фотография щита с рекламой", "TEXT", false, 0, false, "", "", 0),
            }),
        new TableDef(12, "site_owner", "Владельцы мест установки",
                     new FieldDef[] {
                         new FieldDef("owner_id", "Владелец", "INTEGER", true, 1, true, "", "", 0),
                         new FieldDef("owner_name", "ФИО или наименование владельца", "TEXT", true, 0, false,
                                      "", "", 300),
                     }),
        new TableDef(20, "bank", "Банки",
                     new FieldDef[] {
                         new FieldDef("bank_id", "Банк", "INTEGER", true, 1, true, "", "", 0),
                         new FieldDef("bank_name", "Наименование банка", "TEXT", true, 0, false, "", "", 200),
                     }),
        new TableDef(
            21, "billboard_type", "Типы щитов",
            new FieldDef[] {
                new FieldDef("type_id", "Тип щита", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("type_name", "Наименование типа щита", "TEXT", true, 0, false, "", "", 100),
            }),
        new TableDef(
            22, "billboard_state", "Состояния щитов",
            new FieldDef[] {
                new FieldDef("state_id", "Состояние щита", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("state_name", "Наименование состояния щита", "TEXT", true, 0, false, "", "", 50),
            }),
        new TableDef(
            23, "district", "Районы",
            new FieldDef[] {
                new FieldDef("district_id", "Район", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("district_name", "Название района", "TEXT", true, 0, false, "", "", 100),
            }),
        new TableDef(24, "street", "Улица",
                     new FieldDef[] {
                         new FieldDef("street_id", "Улица", "INTEGER", true, 1, true, "", "", 0),
                         new FieldDef("street_name", "Название улицы", "TEXT", true, 0, false, "", "", 200),
                     }),
        new TableDef(25, "legal_form", "Организационно-правовые формы",
                     new FieldDef[] {
                         new FieldDef("legal_form_id", "Организационно-правовая форма", "INTEGER", true, 1,
                                      true, "", "", 0),
                         new FieldDef("okopf_code", "Код по ОК 028-2012", "TEXT", true, 0, false, "", "", 10),
                         new FieldDef("abbreviation", "Аббревиатура", "TEXT", true, 0, false, "", "", 30),
                         new FieldDef("form_name", "Наименование организационно-правовой формы", "TEXT", true,
                                      0, false, "", "", 300),
                     }),
        new TableDef(26, "client_status", "Статусы клиентов",
                     new FieldDef[] {
                         new FieldDef("status_id", "Статус клиента", "INTEGER", true, 1, true, "", "", 0),
                         new FieldDef("status_name", "Наименование статуса клиента", "TEXT", true, 0, false,
                                      "", "", 100),
                     }),
        new TableDef(27, "contact_result", "Результаты контактов",
                     new FieldDef[] {
                         new FieldDef("result_id", "Результат контакта", "INTEGER", true, 1, true, "", "", 0),
                         new FieldDef("result_name", "Наименование результата контакта", "TEXT", true, 0,
                                      false, "", "", 50),
                     }),
        new TableDef(28, "payment_type", "Виды оплаты",
                     new FieldDef[] {
                         new FieldDef("payment_type_id", "Вид оплаты", "INTEGER", true, 1, true, "", "", 0),
                         new FieldDef("payment_type_name", "Наименование вида оплаты", "TEXT", true, 0, false,
                                      "", "", 100),
                     }),
        new TableDef(
            29, "job_position", "Должность",
            new FieldDef[] {
                new FieldDef("position_id", "Должность", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("okpdtr_code", "Код по ОК 016-2025", "TEXT", true, 0, false, "", "", 10),
                new FieldDef("position_name", "Наименование должности", "TEXT", true, 0, false, "", "", 200),
            }),
        new TableDef(
            30, "profession", "Профессия",
            new FieldDef[] {
                new FieldDef("profession_id", "Профессия", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("okpdtr_code", "Код по ОК 016-2025", "TEXT", true, 0, false, "", "", 10),
                new FieldDef("profession_name", "Наименование профессии", "TEXT", true, 0, false, "", "",
                             200),
            }),
        new TableDef(31, "specialty", "Специальность",
                     new FieldDef[] {
                         new FieldDef("specialty_id", "Специальность", "INTEGER", true, 1, true, "", "", 0),
                         new FieldDef("specialty_name", "Наименование специальности", "TEXT", true, 0, false,
                                      "", "", 200),
                     }),
        new TableDef(
            32, "qualification", "Квалификация",
            new FieldDef[] {
                new FieldDef("qualification_id", "Квалификация", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("qualification_name", "Наименование квалификации", "TEXT", true, 0, false, "",
                             "", 200),
            }),
        new TableDef(33, "department", "Подразделения",
                     new FieldDef[] {
                         new FieldDef("department_id", "Подразделение", "INTEGER", true, 1, true, "", "", 0),
                         new FieldDef("department_name", "Наименование структурного подразделения", "TEXT",
                                      true, 0, false, "", "", 200),
                     }),
        new TableDef(34, "personnel_event_type", "Кадровые мероприятия",
                     new FieldDef[] {
                         new FieldDef("event_type_id", "Вид кадрового мероприятия", "INTEGER", true, 1, true,
                                      "", "", 0),
                         new FieldDef("event_type_name", "Наименование вида кадрового мероприятия", "TEXT",
                                      true, 0, false, "", "", 50),
                     }),
        new TableDef(
            35, "document_type", "Виды документов",
            new FieldDef[] {
                new FieldDef("document_type_id", "Вид документа", "INTEGER", true, 1, true, "", "", 0),
                new FieldDef("document_type_name", "Наименование вида документа", "TEXT", true, 0, false, "",
                             "", 100),
            }),
    };
    public static TableDef Get(int id)
    {
        return Array.Find(Tables, t => t.Id == id);
    }
    public static TableDef Named(string name)
    {
        return Array.Find(Tables, t => t.Name == name);
    }
}
}
