PRAGMA foreign_keys = ON;
BEGIN TRANSACTION;

CREATE TABLE bank (
    bank_id INTEGER PRIMARY KEY NOT NULL, -- ID банка
    bank_name TEXT NOT NULL, -- Наименование банка
    CHECK (length(bank_name) <= 200)
) STRICT;

CREATE TABLE billboard (
    registration_no TEXT NOT NULL, -- ID щита (регистрационный номер)
    type_id INTEGER NOT NULL, -- ID типа щита
    district_id INTEGER NOT NULL, -- ID района
    street_id INTEGER NOT NULL, -- ID улицы
    address_details TEXT NOT NULL, -- Дополнительная часть адреса расположения
    location_description TEXT NOT NULL, -- Описание местоположения
    usable_area REAL NOT NULL, -- Полезная площадь
    state_id INTEGER NOT NULL, -- ID состояния щита
    owner_contract_id INTEGER NOT NULL, -- ID договора с владельцем
    CONSTRAINT pk_billboard PRIMARY KEY (registration_no),
    CONSTRAINT fk_billboard_type_id
        FOREIGN KEY (type_id)
        REFERENCES billboard_type (type_id),
    CONSTRAINT fk_billboard_district_id
        FOREIGN KEY (district_id)
        REFERENCES district (district_id),
    CONSTRAINT fk_billboard_street_id
        FOREIGN KEY (street_id)
        REFERENCES street (street_id),
    CONSTRAINT fk_billboard_state_id
        FOREIGN KEY (state_id)
        REFERENCES billboard_state (state_id),
    CONSTRAINT fk_billboard_owner_contract_id
        FOREIGN KEY (owner_contract_id)
        REFERENCES owner_contract (owner_contract_id),
    CONSTRAINT ck_billboard_positive_area
        CHECK (usable_area > 0),
    CHECK (length(registration_no) <= 30),
    CHECK (length(address_details) <= 300),
    CHECK (abs(usable_area) < 100000000)
) STRICT;

CREATE TABLE billboard_state (
    state_id INTEGER PRIMARY KEY NOT NULL, -- ID состояния щита
    state_name TEXT NOT NULL UNIQUE, -- Наименование состояния щита
    CHECK (length(state_name) <= 50),
    CHECK(state_name IN ('свободен','в аренде','ремонт','арбитраж'))
) STRICT;

CREATE TABLE billboard_type (
    type_id INTEGER PRIMARY KEY NOT NULL, -- ID типа щита
    type_name TEXT NOT NULL UNIQUE, -- Наименование типа щита
    CHECK (length(type_name) <= 100)
) STRICT;

CREATE TABLE client (
    client_id INTEGER PRIMARY KEY NOT NULL, -- ID клиента
    organization_name TEXT NOT NULL, -- Название организации
    legal_form_id INTEGER NOT NULL, -- ID организационно-правовой формы
    street_id INTEGER NOT NULL, -- ID улицы
    legal_address_details TEXT NOT NULL, -- Дополнительная часть юридического адреса
    director_name TEXT NOT NULL, -- ФИО руководителя
    director_phone TEXT NOT NULL, -- Телефон руководителя
    contact_name TEXT NOT NULL, -- Ответственное лицо
    contact_phone TEXT NOT NULL, -- Телефон ответственного лица
    bank_id INTEGER, -- ID банка
    account_no TEXT, -- Номер счёта
    tax_id TEXT, -- ИНН
    status_id INTEGER NOT NULL, -- ID статуса клиента
    manager_id INTEGER NOT NULL, -- ID ответственного менеджера
    CONSTRAINT fk_client_legal_form_id
        FOREIGN KEY (legal_form_id)
        REFERENCES legal_form (legal_form_id),
    CONSTRAINT fk_client_street_id
        FOREIGN KEY (street_id)
        REFERENCES street (street_id),
    CONSTRAINT fk_client_bank_id
        FOREIGN KEY (bank_id)
        REFERENCES bank (bank_id),
    CONSTRAINT fk_client_status_id
        FOREIGN KEY (status_id)
        REFERENCES client_status (status_id),
    CONSTRAINT fk_client_manager_id
        FOREIGN KEY (manager_id)
        REFERENCES employee (employee_id),
    CONSTRAINT ck_client_valid_tax_id
        CHECK (tax_id IS NULL OR (length(tax_id) IN (10,12) AND tax_id NOT GLOB '*[^0-9]*')),
    CONSTRAINT ck_client_account_has_bank
        CHECK (account_no IS NULL OR bank_id IS NOT NULL),
    CHECK (length(organization_name) <= 300),
    CHECK (length(legal_address_details) <= 300),
    CHECK (length(director_name) <= 200),
    CHECK (length(director_phone) <= 32),
    CHECK (length(contact_name) <= 200),
    CHECK (length(contact_phone) <= 32),
    CHECK (length(account_no) <= 34),
    CHECK (length(tax_id) <= 12)
) STRICT;

CREATE TABLE client_status (
    status_id INTEGER PRIMARY KEY NOT NULL, -- ID статуса клиента
    status_name TEXT NOT NULL UNIQUE, -- Наименование статуса клиента
    CHECK (length(status_name) <= 100)
) STRICT;

CREATE TABLE contact_history (
    contact_id INTEGER PRIMARY KEY NOT NULL, -- ID контакта
    client_id INTEGER NOT NULL, -- ID клиента
    manager_id INTEGER NOT NULL, -- ID сотрудника-менеджера
    contact_date TEXT NOT NULL, -- Дата контакта
    result_id INTEGER NOT NULL, -- ID результата контакта
    appointment_at TEXT, -- Дата и время предполагаемого заключения договора
    CONSTRAINT fk_contact_history_client_id
        FOREIGN KEY (client_id)
        REFERENCES client (client_id),
    CONSTRAINT fk_contact_history_manager_id
        FOREIGN KEY (manager_id)
        REFERENCES employee (employee_id),
    CONSTRAINT fk_contact_history_result_id
        FOREIGN KEY (result_id)
        REFERENCES contact_result (result_id),
    CONSTRAINT ck_contact_history_appointment_not_before_contact
        CHECK (appointment_at IS NULL OR substr(appointment_at,1,10) >= contact_date),
    CHECK (contact_date IS NULL OR (length(contact_date) = 10
            AND contact_date GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND contact_date >= '0001-01-01'
            AND date(contact_date, '+0 days') IS NOT NULL
            AND date(contact_date, '+0 days') = contact_date)),
    CHECK (appointment_at IS NULL OR (length(appointment_at) = 19
        AND substr(appointment_at,1,10) GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
        AND substr(appointment_at,12,8) GLOB '[0-9][0-9]:[0-9][0-9]:[0-9][0-9]'
        AND substr(appointment_at,1,10) >= '0001-01-01'
        AND datetime(appointment_at, '+0 seconds') IS NOT NULL
        AND datetime(appointment_at, '+0 seconds') = appointment_at)),
    CHECK(appointment_at IS NULL OR result_id=2)
) STRICT;

CREATE TABLE contact_result (
    result_id INTEGER PRIMARY KEY NOT NULL, -- ID результата контакта
    result_name TEXT NOT NULL UNIQUE, -- Наименование результата контакта
    CHECK (length(result_name) <= 50),
    CHECK(result_name IN ('отказ','согласие'))
) STRICT;

CREATE TABLE contract_item (
    item_id INTEGER PRIMARY KEY NOT NULL, -- ID позиции договора
    contract_id INTEGER NOT NULL, -- ID договора
    billboard_no TEXT NOT NULL, -- ID щита
    rent_from TEXT NOT NULL, -- Дата начала аренды
    rent_to TEXT NOT NULL, -- Дата окончания аренды
    rental_cost INTEGER NOT NULL, -- Стоимость аренды щита (коп.)
    manufacturing_cost INTEGER NOT NULL, -- Стоимость изготовления рекламы (коп.)
    photo_uri TEXT, -- Фотография щита с рекламой
    CONSTRAINT fk_contract_item_contract_id
        FOREIGN KEY (contract_id)
        REFERENCES customer_contract (contract_id),
    CONSTRAINT fk_contract_item_billboard_no
        FOREIGN KEY (billboard_no)
        REFERENCES billboard (registration_no),
    CONSTRAINT ck_contract_item_rent_dates
        CHECK (rent_from <= rent_to),
    CONSTRAINT ck_contract_item_nonnegative_costs
        CHECK (rental_cost >= 0 AND manufacturing_cost >= 0),
    CHECK (length(billboard_no) <= 30),
    CHECK (rent_from IS NULL OR (length(rent_from) = 10
            AND rent_from GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND rent_from >= '0001-01-01'
            AND date(rent_from, '+0 days') IS NOT NULL
            AND date(rent_from, '+0 days') = rent_from)),
    CHECK (rent_to IS NULL OR (length(rent_to) = 10
            AND rent_to GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND rent_to >= '0001-01-01'
            AND date(rent_to, '+0 days') IS NOT NULL
            AND date(rent_to, '+0 days') = rent_to)),
    CHECK (rental_cost BETWEEN 0 AND 99999999999999),
    CHECK (manufacturing_cost BETWEEN 0 AND 99999999999999)
) STRICT;

CREATE TABLE customer_contract (
    contract_id INTEGER PRIMARY KEY NOT NULL, -- ID договора
    contract_no TEXT NOT NULL UNIQUE, -- Номер договора
    signed_on TEXT NOT NULL, -- Дата подписания
    client_id INTEGER NOT NULL, -- ID клиента
    responsible_id INTEGER NOT NULL, -- ID ответственного сотрудника
    total_cost INTEGER NOT NULL, -- Общая стоимость договора (коп.)
    payment_type_id INTEGER NOT NULL, -- ID вида оплаты
    additional_terms TEXT, -- Дополнительные условия
    CONSTRAINT fk_customer_contract_client_id
        FOREIGN KEY (client_id)
        REFERENCES client (client_id),
    CONSTRAINT fk_customer_contract_responsible_id
        FOREIGN KEY (responsible_id)
        REFERENCES employee (employee_id),
    CONSTRAINT fk_customer_contract_payment_type_id
        FOREIGN KEY (payment_type_id)
        REFERENCES payment_type (payment_type_id),
    CONSTRAINT ck_customer_contract_nonnegative_total
        CHECK (total_cost >= 0),
    CHECK (length(contract_no) <= 50),
    CHECK (signed_on IS NULL OR (length(signed_on) = 10
            AND signed_on GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND signed_on >= '0001-01-01'
            AND date(signed_on, '+0 days') IS NOT NULL
            AND date(signed_on, '+0 days') = signed_on)),
    CHECK (total_cost BETWEEN 0 AND 99999999999999)
) STRICT;

CREATE TABLE department (
    department_id INTEGER PRIMARY KEY NOT NULL, -- ID структурного подразделения
    department_name TEXT NOT NULL, -- Наименование структурного подразделения
    CHECK (length(department_name) <= 200)
) STRICT;

CREATE TABLE design_work (
    work_id INTEGER PRIMARY KEY NOT NULL, -- ID работы по дизайну
    item_id INTEGER NOT NULL, -- ID позиции договора
    work_name TEXT NOT NULL, -- Наименование работы
    designer_id INTEGER NOT NULL, -- ID сотрудника-дизайнера
    estimated_hours REAL NOT NULL, -- Оценка времени выполнения
    work_cost INTEGER NOT NULL, -- Стоимость работы (коп.)
    completed_on TEXT, -- Дата завершения работы
    CONSTRAINT fk_design_work_item_id
        FOREIGN KEY (item_id)
        REFERENCES contract_item (item_id),
    CONSTRAINT fk_design_work_designer_id
        FOREIGN KEY (designer_id)
        REFERENCES employee (employee_id),
    CONSTRAINT ck_design_work_nonnegative_design
        CHECK (estimated_hours >= 0 AND work_cost >= 0),
    CHECK (length(work_name) <= 300),
    CHECK (abs(estimated_hours) < 100000000),
    CHECK (work_cost BETWEEN 0 AND 99999999999999),
    CHECK (completed_on IS NULL OR (length(completed_on) = 10
            AND completed_on GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND completed_on >= '0001-01-01'
            AND date(completed_on, '+0 days') IS NOT NULL
            AND date(completed_on, '+0 days') = completed_on))
) STRICT;

CREATE TABLE district (
    district_id INTEGER PRIMARY KEY NOT NULL, -- ID района
    district_name TEXT NOT NULL, -- Название района
    CHECK (length(district_name) <= 100)
) STRICT;

CREATE TABLE document_type (
    document_type_id INTEGER PRIMARY KEY NOT NULL, -- ID вида документа
    document_type_name TEXT NOT NULL UNIQUE, -- Наименование вида документа
    CHECK (length(document_type_name) <= 100)
) STRICT;

CREATE TABLE employee (
    employee_id INTEGER PRIMARY KEY NOT NULL, -- ID сотрудника
    full_name TEXT NOT NULL, -- ФИО
    gender TEXT NOT NULL, -- Пол
    birth_date TEXT NOT NULL, -- Дата рождения
    street_id INTEGER NOT NULL, -- ID улицы
    address_details TEXT NOT NULL, -- Дополнительная часть адреса проживания
    experience_months INTEGER NOT NULL, -- Трудовой стаж
    profession_id INTEGER, -- ID профессии
    specialty_id INTEGER, -- ID специальности
    qualification_id INTEGER, -- ID квалификации
    CONSTRAINT fk_employee_street_id
        FOREIGN KEY (street_id)
        REFERENCES street (street_id),
    CONSTRAINT fk_employee_profession_id
        FOREIGN KEY (profession_id)
        REFERENCES profession (profession_id),
    CONSTRAINT fk_employee_specialty_id
        FOREIGN KEY (specialty_id)
        REFERENCES specialty (specialty_id),
    CONSTRAINT fk_employee_qualification_id
        FOREIGN KEY (qualification_id)
        REFERENCES qualification (qualification_id),
    CONSTRAINT ck_employee_nonnegative_experience
        CHECK (experience_months >= 0),
    CHECK (length(full_name) <= 200),
    CHECK (length(gender) <= 20),
    CHECK (birth_date IS NULL OR (length(birth_date) = 10
            AND birth_date GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND birth_date >= '0001-01-01'
            AND date(birth_date, '+0 days') IS NOT NULL
            AND date(birth_date, '+0 days') = birth_date)),
    CHECK (length(address_details) <= 300)
) STRICT;

CREATE TABLE job_position (
    position_id INTEGER PRIMARY KEY NOT NULL, -- ID должности
    okpdtr_code TEXT NOT NULL UNIQUE, -- Код по ОК 016-2025
    position_name TEXT NOT NULL, -- Наименование должности
    CHECK (length(okpdtr_code) <= 10),
    CHECK (length(position_name) <= 200)
) STRICT;

CREATE TABLE legal_form (
    legal_form_id INTEGER PRIMARY KEY NOT NULL, -- ID организационно-правовой формы
    okopf_code TEXT NOT NULL UNIQUE, -- Код по ОК 028-2012
    abbreviation TEXT NOT NULL, -- Аббревиатура
    form_name TEXT NOT NULL, -- Наименование организационно-правовой формы
    CHECK (length(okopf_code) <= 10),
    CHECK (length(abbreviation) <= 30),
    CHECK (length(form_name) <= 300)
) STRICT;

CREATE TABLE lr6_design_audit (
 audit_id INTEGER PRIMARY KEY,
 operation TEXT NOT NULL CHECK(operation IN ('INSERT','UPDATE','DELETE')),
 work_id INTEGER NOT NULL,
 work_name TEXT NOT NULL,
 old_cost INTEGER,
 new_cost INTEGER,
 changed_at TEXT NOT NULL DEFAULT (datetime('now'))
) STRICT;

CREATE TABLE lr6_menu (
 menu_item_id INTEGER PRIMARY KEY,
 parent_menu_item_id INTEGER REFERENCES lr6_menu(menu_item_id),
 menu_name TEXT NOT NULL UNIQUE,
 dll_name TEXT,
 function_name TEXT,
 display_order INTEGER NOT NULL CHECK(display_order>=0),
 CHECK((dll_name IS NULL AND function_name IS NULL)
  OR (dll_name IS NOT NULL AND function_name IS NOT NULL)),
 CHECK((menu_item_id=0 AND parent_menu_item_id IS NULL)
  OR (menu_item_id>0 AND parent_menu_item_id IS NOT NULL))
) STRICT;

CREATE TABLE lr6_permissions (
 user_id INTEGER NOT NULL REFERENCES lr6_users(user_id),
 menu_item_id INTEGER NOT NULL REFERENCES lr6_menu(menu_item_id),
 r INTEGER NOT NULL CHECK(r IN(0,1)),
 w INTEGER NOT NULL CHECK(w IN(0,1)),
 e INTEGER NOT NULL CHECK(e IN(0,1)),
 d INTEGER NOT NULL CHECK(d IN(0,1)),
 PRIMARY KEY(user_id,menu_item_id)
) STRICT;

CREATE TABLE lr6_users (
 user_id INTEGER PRIMARY KEY,
 login TEXT NOT NULL UNIQUE,
 password TEXT NOT NULL CHECK(length(password)=64)
) STRICT;

CREATE TABLE lr78_password_params(user_id INTEGER PRIMARY KEY REFERENCES lr6_users(user_id),salt TEXT NOT NULL,iterations INTEGER NOT NULL CHECK(iterations>=100000)) STRICT;

CREATE TABLE lr78_user_employee(user_id INTEGER PRIMARY KEY REFERENCES lr6_users(user_id),employee_id INTEGER NOT NULL REFERENCES employee(employee_id)) STRICT;

CREATE TABLE manager_district (
    manager_id INTEGER NOT NULL, -- ID сотрудника-менеджера
    district_id INTEGER NOT NULL, -- ID района
    CONSTRAINT pk_manager_district PRIMARY KEY (manager_id, district_id),
    CONSTRAINT fk_manager_district_manager_id
        FOREIGN KEY (manager_id)
        REFERENCES employee (employee_id),
    CONSTRAINT fk_manager_district_district_id
        FOREIGN KEY (district_id)
        REFERENCES district (district_id)
) STRICT;

CREATE TABLE mv_contract_monthly (
    month TEXT PRIMARY KEY NOT NULL,
    contract_count INTEGER NOT NULL CHECK(contract_count>=0),
    total_cost_kopecks INTEGER NOT NULL CHECK(total_cost_kopecks>=0)
) STRICT;

CREATE TABLE owner_contract (
    owner_contract_id INTEGER PRIMARY KEY NOT NULL, -- ID договора с владельцем
    document_uri TEXT NOT NULL, -- Ссылка на файл договора
    owner_id INTEGER NOT NULL, -- ID владельца
    valid_from TEXT NOT NULL, -- Дата начала действия
    valid_to TEXT NOT NULL, -- Дата окончания действия
    CONSTRAINT fk_owner_contract_owner_id
        FOREIGN KEY (owner_id)
        REFERENCES site_owner (owner_id),
    CONSTRAINT ck_owner_contract_valid_dates
        CHECK (valid_from <= valid_to),
    CHECK (valid_from IS NULL OR (length(valid_from) = 10
            AND valid_from GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND valid_from >= '0001-01-01'
            AND date(valid_from, '+0 days') IS NOT NULL
            AND date(valid_from, '+0 days') = valid_from)),
    CHECK (valid_to IS NULL OR (length(valid_to) = 10
            AND valid_to GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND valid_to >= '0001-01-01'
            AND date(valid_to, '+0 days') IS NOT NULL
            AND date(valid_to, '+0 days') = valid_to))
) STRICT;

CREATE TABLE payment (
    payment_id INTEGER PRIMARY KEY NOT NULL, -- ID платежа
    contract_id INTEGER NOT NULL, -- ID договора
    due_on TEXT NOT NULL, -- Плановая дата платежа
    planned_amount INTEGER NOT NULL, -- Плановая сумма (коп.)
    paid_on TEXT, -- Фактическая дата платежа
    paid_amount INTEGER NOT NULL DEFAULT 0, -- Фактическая сумма (коп.)
    CONSTRAINT fk_payment_contract_id
        FOREIGN KEY (contract_id)
        REFERENCES customer_contract (contract_id),
    CONSTRAINT ck_payment_positive_plan
        CHECK (planned_amount > 0),
    CONSTRAINT ck_payment_paid_range
        CHECK (paid_amount >= 0 AND paid_amount <= planned_amount),
    CONSTRAINT ck_payment_settlement_date
        CHECK ((paid_amount = planned_amount AND paid_on IS NOT NULL) OR (paid_amount < planned_amount AND paid_on IS NULL)),
    CHECK (due_on IS NULL OR (length(due_on) = 10
            AND due_on GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND due_on >= '0001-01-01'
            AND date(due_on, '+0 days') IS NOT NULL
            AND date(due_on, '+0 days') = due_on)),
    CHECK (planned_amount BETWEEN 0 AND 99999999999999),
    CHECK (paid_on IS NULL OR (length(paid_on) = 10
            AND paid_on GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND paid_on >= '0001-01-01'
            AND date(paid_on, '+0 days') IS NOT NULL
            AND date(paid_on, '+0 days') = paid_on)),
    CHECK (paid_amount BETWEEN 0 AND 99999999999999)
) STRICT;

CREATE TABLE payment_type (
    payment_type_id INTEGER PRIMARY KEY NOT NULL, -- ID вида оплаты
    payment_type_name TEXT NOT NULL UNIQUE, -- Наименование вида оплаты
    CHECK (length(payment_type_name) <= 100)
) STRICT;

CREATE TABLE personnel_event (
    event_id INTEGER PRIMARY KEY NOT NULL, -- ID кадрового события
    employee_id INTEGER NOT NULL, -- ID сотрудника
    event_type_id INTEGER NOT NULL, -- ID вида кадрового мероприятия
    event_date TEXT NOT NULL, -- Дата мероприятия
    workplace TEXT NOT NULL, -- Место работы
    position_id INTEGER, -- ID должности
    department_id INTEGER, -- ID структурного подразделения
    document_type_id INTEGER NOT NULL, -- ID вида документа
    basis_document_date TEXT NOT NULL, -- Дата документа-основания
    basis_document_no TEXT NOT NULL, -- Номер документа-основания
    dismissal_reason TEXT, -- Причина прекращения трудового договора
    CONSTRAINT fk_personnel_event_employee_id
        FOREIGN KEY (employee_id)
        REFERENCES employee (employee_id),
    CONSTRAINT fk_personnel_event_event_type_id
        FOREIGN KEY (event_type_id)
        REFERENCES personnel_event_type (event_type_id),
    CONSTRAINT fk_personnel_event_position_id
        FOREIGN KEY (position_id)
        REFERENCES job_position (position_id),
    CONSTRAINT fk_personnel_event_department_id
        FOREIGN KEY (department_id)
        REFERENCES department (department_id),
    CONSTRAINT fk_personnel_event_document_type_id
        FOREIGN KEY (document_type_id)
        REFERENCES document_type (document_type_id),
    CHECK (event_date IS NULL OR (length(event_date) = 10
            AND event_date GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND event_date >= '0001-01-01'
            AND date(event_date, '+0 days') IS NOT NULL
            AND date(event_date, '+0 days') = event_date)),
    CHECK (length(workplace) <= 300),
    CHECK (basis_document_date IS NULL OR (length(basis_document_date) = 10
            AND basis_document_date GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'
            AND basis_document_date >= '0001-01-01'
            AND date(basis_document_date, '+0 days') IS NOT NULL
            AND date(basis_document_date, '+0 days') = basis_document_date)),
    CHECK (length(basis_document_no) <= 50),
    CHECK(basis_document_date<=event_date)
) STRICT;

CREATE TABLE personnel_event_type (
    event_type_id INTEGER PRIMARY KEY NOT NULL, -- ID вида кадрового мероприятия
    event_type_name TEXT NOT NULL UNIQUE, -- Наименование вида кадрового мероприятия
    CHECK (length(event_type_name) <= 50),
    CHECK(event_type_name IN ('приём','увольнение','перевод'))
) STRICT;

CREATE TABLE profession (
    profession_id INTEGER PRIMARY KEY NOT NULL, -- ID профессии
    okpdtr_code TEXT NOT NULL UNIQUE, -- Код по ОК 016-2025
    profession_name TEXT NOT NULL, -- Наименование профессии
    CHECK (length(okpdtr_code) <= 10),
    CHECK (length(profession_name) <= 200)
) STRICT;

CREATE TABLE qualification (
    qualification_id INTEGER PRIMARY KEY NOT NULL, -- ID квалификации
    qualification_name TEXT NOT NULL, -- Наименование квалификации
    CHECK (length(qualification_name) <= 200)
) STRICT;

CREATE TABLE site_owner (
    owner_id INTEGER PRIMARY KEY NOT NULL, -- ID владельца
    owner_name TEXT NOT NULL, -- ФИО или наименование владельца
    CHECK (length(owner_name) <= 300)
) STRICT;

CREATE TABLE specialty (
    specialty_id INTEGER PRIMARY KEY NOT NULL, -- ID специальности
    specialty_name TEXT NOT NULL, -- Наименование специальности
    CHECK (length(specialty_name) <= 200)
) STRICT;

CREATE TABLE street (
    street_id INTEGER PRIMARY KEY NOT NULL, -- ID улицы
    street_name TEXT NOT NULL, -- Название улицы
    CHECK (length(street_name) <= 200)
) STRICT;

CREATE UNIQUE INDEX ux_bank_bank_id
ON bank(bank_id);

CREATE UNIQUE INDEX ux_billboard_registration_no
ON billboard(registration_no);

CREATE UNIQUE INDEX ux_billboard_state_state_id
ON billboard_state(state_id);

CREATE UNIQUE INDEX ux_billboard_state_state_name
ON billboard_state(state_name);

CREATE UNIQUE INDEX ux_billboard_type_type_id
ON billboard_type(type_id);

CREATE UNIQUE INDEX ux_billboard_type_type_name
ON billboard_type(type_name);

CREATE UNIQUE INDEX ux_client_bank_id_account_no
ON client(bank_id, account_no);

CREATE UNIQUE INDEX ux_client_client_id
ON client(client_id);

CREATE UNIQUE INDEX ux_client_status_status_id
ON client_status(status_id);

CREATE UNIQUE INDEX ux_client_status_status_name
ON client_status(status_name);

CREATE UNIQUE INDEX ux_client_tax_id
ON client(tax_id);

CREATE UNIQUE INDEX ux_contact_history_contact_id
ON contact_history(contact_id);

CREATE UNIQUE INDEX ux_contact_result_result_id
ON contact_result(result_id);

CREATE UNIQUE INDEX ux_contact_result_result_name
ON contact_result(result_name);

CREATE UNIQUE INDEX ux_contract_item_item_id
ON contract_item(item_id);

CREATE UNIQUE INDEX ux_customer_contract_contract_id
ON customer_contract(contract_id);

CREATE UNIQUE INDEX ux_customer_contract_contract_no
ON customer_contract(contract_no);

CREATE UNIQUE INDEX ux_department_department_id
ON department(department_id);

CREATE UNIQUE INDEX ux_design_work_work_id
ON design_work(work_id);

CREATE UNIQUE INDEX ux_district_district_id
ON district(district_id);

CREATE UNIQUE INDEX ux_document_type_document_type_id
ON document_type(document_type_id);

CREATE UNIQUE INDEX ux_document_type_document_type_name
ON document_type(document_type_name);

CREATE UNIQUE INDEX ux_employee_employee_id
ON employee(employee_id);

CREATE UNIQUE INDEX ux_job_position_okpdtr_code
ON job_position(okpdtr_code);

CREATE UNIQUE INDEX ux_job_position_position_id
ON job_position(position_id);

CREATE UNIQUE INDEX ux_legal_form_legal_form_id
ON legal_form(legal_form_id);

CREATE UNIQUE INDEX ux_legal_form_okopf_code
ON legal_form(okopf_code);

CREATE UNIQUE INDEX ux_manager_district_manager_id_district_id
ON manager_district(manager_id, district_id);

CREATE UNIQUE INDEX ux_owner_contract_document_uri
ON owner_contract(document_uri);

CREATE UNIQUE INDEX ux_owner_contract_owner_contract_id
ON owner_contract(owner_contract_id);

CREATE UNIQUE INDEX ux_payment_payment_id
ON payment(payment_id);

CREATE UNIQUE INDEX ux_payment_type_payment_type_id
ON payment_type(payment_type_id);

CREATE UNIQUE INDEX ux_payment_type_payment_type_name
ON payment_type(payment_type_name);

CREATE UNIQUE INDEX ux_personnel_event_event_id
ON personnel_event(event_id);

CREATE UNIQUE INDEX ux_personnel_event_type_event_type_id
ON personnel_event_type(event_type_id);

CREATE UNIQUE INDEX ux_personnel_event_type_event_type_name
ON personnel_event_type(event_type_name);

CREATE UNIQUE INDEX ux_profession_okpdtr_code
ON profession(okpdtr_code);

CREATE UNIQUE INDEX ux_profession_profession_id
ON profession(profession_id);

CREATE UNIQUE INDEX ux_qualification_qualification_id
ON qualification(qualification_id);

CREATE UNIQUE INDEX ux_site_owner_owner_id
ON site_owner(owner_id);

CREATE UNIQUE INDEX ux_specialty_specialty_id
ON specialty(specialty_id);

CREATE UNIQUE INDEX ux_street_street_id
ON street(street_id);

CREATE VIEW v_contract_monthly AS
SELECT strftime('%Y-%m',signed_on) AS month,
       count(*) AS contract_count,
       sum(total_cost) AS total_cost_kopecks
FROM customer_contract GROUP BY strftime('%Y-%m',signed_on);

CREATE VIEW v_free_billboards AS
SELECT b.* FROM billboard b
WHERE b.state_id=(SELECT state_id FROM billboard_state
                  WHERE state_name='свободен')
  AND NOT EXISTS (SELECT 1 FROM contract_item i
      WHERE i.billboard_no=b.registration_no
      AND date('now','localtime') BETWEEN i.rent_from AND i.rent_to);

CREATE VIEW v_large_free_billboards AS
SELECT * FROM v_free_billboards WHERE usable_area>=18;

CREATE TRIGGER lr6_design_delete AFTER DELETE ON design_work
BEGIN
 INSERT INTO lr6_design_audit(operation,work_id,work_name,old_cost)
 VALUES('DELETE',OLD.work_id,OLD.work_name,OLD.work_cost);
END;

CREATE TRIGGER lr6_design_insert AFTER INSERT ON design_work
BEGIN
 INSERT INTO lr6_design_audit(operation,work_id,work_name,new_cost)
 VALUES('INSERT',NEW.work_id,NEW.work_name,NEW.work_cost);
END;

CREATE TRIGGER lr6_design_update AFTER UPDATE ON design_work
BEGIN
 INSERT INTO lr6_design_audit(operation,work_id,work_name,old_cost,new_cost)
 VALUES('UPDATE',NEW.work_id,NEW.work_name,OLD.work_cost,NEW.work_cost);
END;

CREATE TRIGGER lr6_rent_insert
BEFORE INSERT ON contract_item
WHEN EXISTS (
 SELECT 1 FROM contract_item i
 WHERE i.billboard_no=NEW.billboard_no
 AND NEW.rent_from<=i.rent_to AND NEW.rent_to>=i.rent_from)
BEGIN
 SELECT RAISE(ABORT,'Период аренды щита пересекается с существующим');
END;

CREATE TRIGGER lr6_rent_update
BEFORE UPDATE OF billboard_no,rent_from,rent_to ON contract_item
WHEN EXISTS (
 SELECT 1 FROM contract_item i
 WHERE i.billboard_no=NEW.billboard_no AND i.item_id<>OLD.item_id
 AND NEW.rent_from<=i.rent_to AND NEW.rent_to>=i.rent_from)
BEGIN
 SELECT RAISE(ABORT,'Период аренды щита пересекается с существующим');
END;

CREATE TRIGGER v_free_billboards_delete
INSTEAD OF DELETE ON v_free_billboards
BEGIN
    DELETE FROM billboard WHERE registration_no=OLD.registration_no;
END;

CREATE TRIGGER v_free_billboards_insert
INSTEAD OF INSERT ON v_free_billboards
BEGIN
    SELECT CASE WHEN ((SELECT state_name FROM billboard_state WHERE state_id=NEW.state_id)='свободен'
      AND NOT EXISTS (SELECT 1 FROM contract_item i
          WHERE i.billboard_no=NEW.registration_no
          AND date('now','localtime') BETWEEN i.rent_from AND i.rent_to)) IS NOT TRUE
      THEN RAISE(ABORT,'CHECK OPTION: щит должен быть свободен и не арендован сегодня') END;
    INSERT INTO billboard (registration_no, type_id, district_id, street_id, address_details, location_description, usable_area, state_id, owner_contract_id)
    VALUES (NEW.registration_no, NEW.type_id, NEW.district_id, NEW.street_id, NEW.address_details, NEW.location_description, NEW.usable_area, NEW.state_id, NEW.owner_contract_id);
END;

CREATE TRIGGER v_free_billboards_update
INSTEAD OF UPDATE ON v_free_billboards
BEGIN
    SELECT CASE WHEN ((SELECT state_name FROM billboard_state WHERE state_id=NEW.state_id)='свободен'
      AND NOT EXISTS (SELECT 1 FROM contract_item i
          WHERE i.billboard_no=NEW.registration_no
          AND date('now','localtime') BETWEEN i.rent_from AND i.rent_to)) IS NOT TRUE
      THEN RAISE(ABORT,'CHECK OPTION: щит должен быть свободен и не арендован сегодня') END;
    UPDATE billboard SET
        registration_no=NEW.registration_no,
        type_id=NEW.type_id,
        district_id=NEW.district_id,
        street_id=NEW.street_id,
        address_details=NEW.address_details,
        location_description=NEW.location_description,
        usable_area=NEW.usable_area,
        state_id=NEW.state_id,
        owner_contract_id=NEW.owner_contract_id
    WHERE registration_no=OLD.registration_no;
END;

CREATE TRIGGER v_large_free_billboards_delete
INSTEAD OF DELETE ON v_large_free_billboards
BEGIN
    DELETE FROM v_free_billboards WHERE registration_no=OLD.registration_no;
END;

CREATE TRIGGER v_large_free_billboards_insert
INSTEAD OF INSERT ON v_large_free_billboards
BEGIN
    SELECT CASE WHEN (NEW.usable_area>=18) IS NOT TRUE
      THEN RAISE(ABORT,'CHECK OPTION: площадь щита должна быть не менее 18 м2') END;
    INSERT INTO v_free_billboards (registration_no, type_id, district_id, street_id, address_details, location_description, usable_area, state_id, owner_contract_id)
    VALUES (NEW.registration_no, NEW.type_id, NEW.district_id, NEW.street_id, NEW.address_details, NEW.location_description, NEW.usable_area, NEW.state_id, NEW.owner_contract_id);
END;

CREATE TRIGGER v_large_free_billboards_update
INSTEAD OF UPDATE ON v_large_free_billboards
BEGIN
    SELECT CASE WHEN (NEW.usable_area>=18) IS NOT TRUE
      THEN RAISE(ABORT,'CHECK OPTION: площадь щита должна быть не менее 18 м2') END;
    UPDATE v_free_billboards SET
        registration_no=NEW.registration_no,
        type_id=NEW.type_id,
        district_id=NEW.district_id,
        street_id=NEW.street_id,
        address_details=NEW.address_details,
        location_description=NEW.location_description,
        usable_area=NEW.usable_area,
        state_id=NEW.state_id,
        owner_contract_id=NEW.owner_contract_id
    WHERE registration_no=OLD.registration_no;
END;

COMMIT;
