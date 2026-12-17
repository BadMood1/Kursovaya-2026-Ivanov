PRAGMA foreign_keys=OFF;
BEGIN TRANSACTION;
CREATE TABLE bank (
    bank_id INTEGER PRIMARY KEY NOT NULL, -- ID банка
    bank_name TEXT NOT NULL, -- Наименование банка
    CHECK (length(bank_name) <= 200)
) STRICT;
INSERT INTO "bank" VALUES(1,'Учебный банк 01');
INSERT INTO "bank" VALUES(2,'Учебный банк 02');
INSERT INTO "bank" VALUES(3,'Учебный банк 03');
INSERT INTO "bank" VALUES(4,'Учебный банк 04');
INSERT INTO "bank" VALUES(5,'Учебный банк 05');
INSERT INTO "bank" VALUES(6,'Учебный банк 06');
INSERT INTO "bank" VALUES(7,'Учебный банк 07');
INSERT INTO "bank" VALUES(8,'Учебный банк 08');
INSERT INTO "bank" VALUES(9,'Учебный банк 09');
INSERT INTO "bank" VALUES(10,'Учебный банк 10');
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
INSERT INTO "billboard" VALUES('НСК-001',1,1,1,'д. 2','Учебная площадка 01',18.0,2,1);
INSERT INTO "billboard" VALUES('НСК-002',2,2,2,'д. 4','Учебная площадка 02',18.0,2,2);
INSERT INTO "billboard" VALUES('НСК-003',3,3,3,'д. 6','Учебная площадка 03',18.0,2,3);
INSERT INTO "billboard" VALUES('НСК-004',4,4,4,'д. 8','Учебная площадка 04',18.0,2,4);
INSERT INTO "billboard" VALUES('НСК-005',5,5,5,'д. 10','Учебная площадка 05',18.0,2,5);
INSERT INTO "billboard" VALUES('НСК-006',6,6,6,'д. 12','Учебная площадка 06',18.0,2,6);
INSERT INTO "billboard" VALUES('НСК-007',7,7,7,'д. 14','Учебная площадка 07',18.0,2,7);
INSERT INTO "billboard" VALUES('НСК-008',8,8,8,'д. 16','Учебная площадка 08',18.0,2,8);
INSERT INTO "billboard" VALUES('НСК-009',9,9,9,'д. 18','Учебная площадка 09',18.0,1,9);
INSERT INTO "billboard" VALUES('НСК-010',10,10,10,'д. 20','Учебная площадка 10',18.0,1,10);
INSERT INTO "billboard" VALUES('НСК-011',1,1,1,'д. 22','Учебная площадка 11',12.0,1,1);
INSERT INTO "billboard" VALUES('НСК-012',2,2,2,'д. 24','Учебная площадка 12',12.0,1,2);
INSERT INTO "billboard" VALUES('НСК-013',3,3,3,'д. 26','Учебная площадка 13',12.0,1,3);
INSERT INTO "billboard" VALUES('НСК-014',4,4,4,'д. 28','Учебная площадка 14',12.0,1,4);
INSERT INTO "billboard" VALUES('НСК-015',5,5,5,'д. 30','Учебная площадка 15',12.0,3,5);
INSERT INTO "billboard" VALUES('НСК-016',6,6,6,'д. 32','Учебная площадка 16',12.0,3,6);
INSERT INTO "billboard" VALUES('НСК-017',7,7,7,'д. 34','Учебная площадка 17',12.0,3,7);
INSERT INTO "billboard" VALUES('НСК-018',8,8,8,'д. 36','Учебная площадка 18',12.0,4,8);
INSERT INTO "billboard" VALUES('НСК-019',9,9,9,'д. 38','Учебная площадка 19',12.0,4,9);
INSERT INTO "billboard" VALUES('НСК-020',10,10,10,'д. 40','Учебная площадка 20',12.0,4,10);
INSERT INTO "billboard" VALUES('ЛР5-901',1,1,1,'д. 101','Учебный щит ЛР5',18.0,1,1);
INSERT INTO "billboard" VALUES('ЛР5-902',1,1,1,'д. 102','Учебный щит ЛР5',18.0,1,1);
CREATE TABLE billboard_state (
    state_id INTEGER PRIMARY KEY NOT NULL, -- ID состояния щита
    state_name TEXT NOT NULL UNIQUE, -- Наименование состояния щита
    CHECK (length(state_name) <= 50),
    CHECK(state_name IN ('свободен','в аренде','ремонт','арбитраж'))
) STRICT;
INSERT INTO "billboard_state" VALUES(1,'свободен');
INSERT INTO "billboard_state" VALUES(2,'в аренде');
INSERT INTO "billboard_state" VALUES(3,'ремонт');
INSERT INTO "billboard_state" VALUES(4,'арбитраж');
CREATE TABLE billboard_type (
    type_id INTEGER PRIMARY KEY NOT NULL, -- ID типа щита
    type_name TEXT NOT NULL UNIQUE, -- Наименование типа щита
    CHECK (length(type_name) <= 100)
) STRICT;
INSERT INTO "billboard_type" VALUES(1,'Билборд 3×6');
INSERT INTO "billboard_type" VALUES(2,'Ситиборд');
INSERT INTO "billboard_type" VALUES(3,'Ситилайт');
INSERT INTO "billboard_type" VALUES(4,'Пиллар');
INSERT INTO "billboard_type" VALUES(5,'Суперсайт');
INSERT INTO "billboard_type" VALUES(6,'Суперборд');
INSERT INTO "billboard_type" VALUES(7,'Брандмауэр');
INSERT INTO "billboard_type" VALUES(8,'Панель-кронштейн');
INSERT INTO "billboard_type" VALUES(9,'Рекламная тумба');
INSERT INTO "billboard_type" VALUES(10,'Скроллер');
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
INSERT INTO "client" VALUES(1,'Учебный клиент 01',1,1,'д. 1, офис 2','Иванов Алексей Сергеевич','+7-000-100-0001','Зайцева Дарья Романовна','+7-000-200-0001',1,'40702000000000000001','5401000001',1,1);
INSERT INTO "client" VALUES(2,'Учебный клиент 02',2,2,'д. 2, офис 3','Петрова Марина Викторовна','+7-000-100-0002','Белов Сергей Ильич','+7-000-200-0002',2,'40702000000000000002','5401000002',2,2);
INSERT INTO "client" VALUES(3,'Учебный клиент 03',3,3,'д. 3, офис 4','Смирнов Павел Андреевич','+7-000-100-0003','Комарова Алиса Олеговна','+7-000-200-0003',3,'40702000000000000003','5401000003',3,3);
INSERT INTO "client" VALUES(4,'Учебный клиент 04',4,4,'д. 4, офис 5','Кузнецова Елена Игоревна','+7-000-100-0004','Киселёв Николай Андреевич','+7-000-200-0004',4,'40702000000000000004','5401000004',4,4);
INSERT INTO "client" VALUES(5,'Учебный клиент 05',5,5,'д. 5, офис 6','Новиков Роман Олегович','+7-000-100-0005','Сидорова Полина Викторовна','+7-000-200-0005',5,'40702000000000000005','5401000005',5,5);
INSERT INTO "client" VALUES(6,'Учебный клиент 06',6,6,'д. 6, офис 7','Соколова Анна Петровна','+7-000-100-0006','Макаров Евгений Павлович','+7-000-200-0006',6,'40702000000000000006','5401000006',6,6);
INSERT INTO "client" VALUES(7,'Учебный клиент 07',7,7,'д. 7, офис 8','Попов Артём Валерьевич','+7-000-100-0007','Соловьёва Ксения Валерьевна','+7-000-200-0007',7,'40702000000000000007','5401000007',7,7);
INSERT INTO "client" VALUES(8,'Учебный клиент 08',8,8,'д. 8, офис 9','Васильева Наталья Дмитриевна','+7-000-100-0008','Захаров Олег Иванович','+7-000-200-0008',8,'40702000000000000008','5401000008',8,8);
INSERT INTO "client" VALUES(9,'Учебный клиент 09',9,9,'д. 9, офис 10','Михайлов Илья Александрович','+7-000-100-0009','Борисова Екатерина Львовна','+7-000-200-0009',9,'40702000000000000009','5401000009',9,9);
INSERT INTO "client" VALUES(10,'Учебный клиент 10',10,10,'д. 10, офис 11','Фёдорова Ольга Владимировна','+7-000-100-0010','Гусев Михаил Степанович','+7-000-200-0010',10,'40702000000000000010','5401000010',10,10);
INSERT INTO "client" VALUES(11,'Учебный клиент 11',1,1,'д. 11, офис 12','Морозов Денис Николаевич','+7-000-100-0011','Тихонова Екатерина Сергеевна','+7-000-200-0011',1,'40702000000000000011','5401000011',1,1);
INSERT INTO "client" VALUES(12,'Учебный клиент 12',2,2,'д. 12, офис 13','Волкова Ирина Юрьевна','+7-000-100-0012','Фролов Дмитрий Петрович','+7-000-200-0012',2,'40702000000000000012','5401000012',2,2);
INSERT INTO "client" VALUES(13,'Учебный клиент 13',3,3,'д. 13, офис 14','Алексеев Максим Борисович','+7-000-100-0013','Крылова София Алексеевна','+7-000-200-0013',3,'40702000000000000013','5401000013',3,3);
INSERT INTO "client" VALUES(14,'Учебный клиент 14',4,4,'д. 14, офис 15','Лебедева Вера Анатольевна','+7-000-100-0014','Медведев Антон Васильевич','+7-000-200-0014',4,'40702000000000000014','5401000014',4,4);
INSERT INTO "client" VALUES(15,'Учебный клиент 15',5,5,'д. 15, офис 16','Семёнов Кирилл Романович','+7-000-100-0015','Савельева Надежда Викторовна','+7-000-200-0015',5,'40702000000000000015','5401000015',1,5);
INSERT INTO "client" VALUES(16,'Учебный клиент 16',6,6,'д. 16, офис 17','Егорова Татьяна Алексеевна','+7-000-100-0016','Котов Владислав Игоревич','+7-000-200-0016',6,'40702000000000000016','5401000016',2,6);
INSERT INTO "client" VALUES(17,'Учебный клиент 17',7,7,'д. 17, офис 18','Павлов Виктор Леонидович','+7-000-100-0017','Богданова Валерия Денисовна','+7-000-200-0017',7,'40702000000000000017','5401000017',3,7);
INSERT INTO "client" VALUES(18,'Учебный клиент 18',8,8,'д. 18, офис 19','Ковалева Светлана Ивановна','+7-000-100-0018','Ильин Фёдор Константинович','+7-000-200-0018',8,'40702000000000000018','5401000018',4,8);
INSERT INTO "client" VALUES(19,'Учебный клиент 19',9,9,'д. 19, офис 20','Орлов Андрей Михайлович','+7-000-100-0019','Калинина Алина Александровна','+7-000-200-0019',9,'40702000000000000019','5401000019',1,9);
INSERT INTO "client" VALUES(20,'Учебный клиент 20',10,10,'д. 20, офис 21','Громова Юлия Евгеньевна','+7-000-100-0020','Зуев Константин Романович','+7-000-200-0020',10,'40702000000000000020','5401000020',2,10);
CREATE TABLE client_status (
    status_id INTEGER PRIMARY KEY NOT NULL, -- ID статуса клиента
    status_name TEXT NOT NULL UNIQUE, -- Наименование статуса клиента
    CHECK (length(status_name) <= 100)
) STRICT;
INSERT INTO "client_status" VALUES(1,'Потенциальный');
INSERT INTO "client_status" VALUES(2,'Первичный контакт');
INSERT INTO "client_status" VALUES(3,'Переговоры');
INSERT INTO "client_status" VALUES(4,'Согласование условий');
INSERT INTO "client_status" VALUES(5,'Готов к договору');
INSERT INTO "client_status" VALUES(6,'Действующий');
INSERT INTO "client_status" VALUES(7,'Постоянный');
INSERT INTO "client_status" VALUES(8,'Временная пауза');
INSERT INTO "client_status" VALUES(9,'Завершил сотрудничество');
INSERT INTO "client_status" VALUES(10,'Отказался');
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
INSERT INTO "contact_history" VALUES(1,1,1,'2026-09-26',2,'2026-09-27 12:00:00');
INSERT INTO "contact_history" VALUES(2,2,2,'2026-09-27',2,'2026-09-28 12:00:00');
INSERT INTO "contact_history" VALUES(3,3,3,'2026-09-28',1,NULL);
INSERT INTO "contact_history" VALUES(4,4,4,'2026-09-29',2,'2026-09-30 12:00:00');
INSERT INTO "contact_history" VALUES(5,5,5,'2026-09-30',2,'2026-10-01 12:00:00');
INSERT INTO "contact_history" VALUES(6,6,6,'2026-10-01',1,NULL);
INSERT INTO "contact_history" VALUES(7,7,7,'2026-10-02',2,'2026-10-03 12:00:00');
INSERT INTO "contact_history" VALUES(8,8,8,'2026-10-03',2,'2026-10-04 12:00:00');
INSERT INTO "contact_history" VALUES(9,9,9,'2026-10-04',1,NULL);
INSERT INTO "contact_history" VALUES(10,10,10,'2026-10-05',2,'2026-10-06 12:00:00');
INSERT INTO "contact_history" VALUES(11,11,1,'2026-10-06',2,'2026-10-07 12:00:00');
INSERT INTO "contact_history" VALUES(12,12,2,'2026-10-07',1,NULL);
INSERT INTO "contact_history" VALUES(13,13,3,'2026-10-08',2,'2026-10-09 12:00:00');
INSERT INTO "contact_history" VALUES(14,14,4,'2026-10-09',2,'2026-10-10 12:00:00');
INSERT INTO "contact_history" VALUES(15,15,5,'2026-10-10',1,NULL);
INSERT INTO "contact_history" VALUES(16,16,6,'2026-10-11',2,'2026-10-12 12:00:00');
INSERT INTO "contact_history" VALUES(17,17,7,'2026-10-12',2,'2026-10-13 12:00:00');
INSERT INTO "contact_history" VALUES(18,18,8,'2026-10-13',1,NULL);
INSERT INTO "contact_history" VALUES(19,19,9,'2026-10-14',2,'2026-10-15 12:00:00');
INSERT INTO "contact_history" VALUES(20,20,10,'2026-10-15',2,'2026-10-16 12:00:00');
INSERT INTO "contact_history" VALUES(21,1,1,'2026-10-16',1,NULL);
INSERT INTO "contact_history" VALUES(22,2,2,'2026-10-17',2,'2026-10-18 12:00:00');
INSERT INTO "contact_history" VALUES(23,3,3,'2026-10-18',2,'2026-10-19 12:00:00');
INSERT INTO "contact_history" VALUES(24,4,4,'2026-10-19',1,NULL);
INSERT INTO "contact_history" VALUES(25,5,5,'2026-10-20',2,'2026-10-21 12:00:00');
INSERT INTO "contact_history" VALUES(26,6,6,'2026-10-21',2,'2026-10-22 12:00:00');
INSERT INTO "contact_history" VALUES(27,7,7,'2026-10-22',1,NULL);
INSERT INTO "contact_history" VALUES(28,8,8,'2026-10-23',2,'2026-10-24 12:00:00');
INSERT INTO "contact_history" VALUES(29,9,9,'2026-10-24',2,'2026-10-25 12:00:00');
INSERT INTO "contact_history" VALUES(30,10,10,'2026-10-25',1,NULL);
INSERT INTO "contact_history" VALUES(31,11,1,'2026-10-26',2,'2026-10-27 12:00:00');
INSERT INTO "contact_history" VALUES(32,12,2,'2026-10-27',2,'2026-10-28 12:00:00');
INSERT INTO "contact_history" VALUES(33,13,3,'2026-10-28',1,NULL);
INSERT INTO "contact_history" VALUES(34,14,4,'2026-10-29',2,'2026-10-30 12:00:00');
INSERT INTO "contact_history" VALUES(35,15,5,'2026-10-30',2,'2026-10-31 12:00:00');
INSERT INTO "contact_history" VALUES(36,16,6,'2026-10-31',1,NULL);
INSERT INTO "contact_history" VALUES(37,17,7,'2026-11-01',2,'2026-11-02 12:00:00');
INSERT INTO "contact_history" VALUES(38,18,8,'2026-11-02',2,'2026-11-03 12:00:00');
INSERT INTO "contact_history" VALUES(39,19,9,'2026-11-03',1,NULL);
INSERT INTO "contact_history" VALUES(40,20,10,'2026-11-04',2,'2026-11-05 12:00:00');
CREATE TABLE contact_result (
    result_id INTEGER PRIMARY KEY NOT NULL, -- ID результата контакта
    result_name TEXT NOT NULL UNIQUE, -- Наименование результата контакта
    CHECK (length(result_name) <= 50),
    CHECK(result_name IN ('отказ','согласие'))
) STRICT;
INSERT INTO "contact_result" VALUES(1,'отказ');
INSERT INTO "contact_result" VALUES(2,'согласие');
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
INSERT INTO "contract_item" VALUES(1,1,'НСК-001','2026-11-05','2026-12-05',110000,20000,'images/rental-01-1.jpg');
INSERT INTO "contract_item" VALUES(2,1,'НСК-002','2026-11-05','2026-12-05',110000,20000,'images/rental-01-2.jpg');
INSERT INTO "contract_item" VALUES(3,2,'НСК-003','2026-11-05','2026-12-05',120000,20000,'images/rental-02-1.jpg');
INSERT INTO "contract_item" VALUES(4,2,'НСК-004','2026-11-05','2026-12-05',120000,20000,'images/rental-02-2.jpg');
INSERT INTO "contract_item" VALUES(5,3,'НСК-005','2026-11-05','2026-12-05',130000,20000,'images/rental-03-1.jpg');
INSERT INTO "contract_item" VALUES(6,3,'НСК-006','2026-11-05','2026-12-05',130000,20000,'images/rental-03-2.jpg');
INSERT INTO "contract_item" VALUES(7,4,'НСК-007','2026-11-05','2026-12-05',140000,20000,'images/rental-04-1.jpg');
INSERT INTO "contract_item" VALUES(8,4,'НСК-008','2026-11-05','2026-12-05',140000,20000,'images/rental-04-2.jpg');
INSERT INTO "contract_item" VALUES(9,5,'НСК-009','2026-07-02','2026-07-31',150000,20000,'images/rental-05-1.jpg');
INSERT INTO "contract_item" VALUES(10,5,'НСК-010','2026-07-02','2026-07-31',150000,20000,'images/rental-05-2.jpg');
INSERT INTO "contract_item" VALUES(11,6,'НСК-001','2026-03-02','2026-03-31',160000,20000,'images/rental-06-1.jpg');
INSERT INTO "contract_item" VALUES(12,6,'НСК-002','2026-03-02','2026-03-31',160000,20000,'images/rental-06-2.jpg');
INSERT INTO "contract_item" VALUES(13,7,'НСК-003','2025-11-02','2025-12-01',170000,20000,'images/rental-07-1.jpg');
INSERT INTO "contract_item" VALUES(14,7,'НСК-004','2025-11-02','2025-12-01',170000,20000,'images/rental-07-2.jpg');
INSERT INTO "contract_item" VALUES(15,8,'НСК-005','2025-07-02','2025-07-31',180000,20000,'images/rental-08-1.jpg');
INSERT INTO "contract_item" VALUES(16,8,'НСК-006','2025-07-02','2025-07-31',180000,20000,'images/rental-08-2.jpg');
INSERT INTO "contract_item" VALUES(17,9,'НСК-007','2025-03-02','2025-03-31',190000,20000,'images/rental-09-1.jpg');
INSERT INTO "contract_item" VALUES(18,9,'НСК-008','2025-03-02','2025-03-31',190000,20000,'images/rental-09-2.jpg');
INSERT INTO "contract_item" VALUES(19,10,'НСК-009','2024-11-02','2024-12-01',200000,20000,'images/rental-10-1.jpg');
INSERT INTO "contract_item" VALUES(20,10,'НСК-010','2024-11-02','2024-12-01',200000,20000,'images/rental-10-2.jpg');
INSERT INTO "contract_item" VALUES(501,501,'ЛР5-901','2026-11-27','2026-12-26',100000,0,'photos/lab5-901.jpg');
INSERT INTO "contract_item" VALUES(78001,78001,'НСК-009','2026-12-10','2026-12-20',300000,100000,NULL);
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
INSERT INTO "customer_contract" VALUES(1,'РА-001','2026-11-01',1,1,320000,1,'Учебный договор на два щита и дизайн');
INSERT INTO "customer_contract" VALUES(2,'РА-002','2026-11-01',2,2,340000,2,'Учебный договор на два щита и дизайн');
INSERT INTO "customer_contract" VALUES(3,'РА-003','2026-11-01',3,3,360000,3,'Учебный договор на два щита и дизайн');
INSERT INTO "customer_contract" VALUES(4,'РА-004','2026-11-01',4,4,380000,4,'Учебный договор на два щита и дизайн');
INSERT INTO "customer_contract" VALUES(5,'РА-005','2026-07-01',5,5,400000,5,'Учебный договор на два щита и дизайн');
INSERT INTO "customer_contract" VALUES(6,'РА-006','2026-03-01',6,6,420000,6,'Учебный договор на два щита и дизайн');
INSERT INTO "customer_contract" VALUES(7,'РА-007','2025-11-01',7,7,440000,7,'Учебный договор на два щита и дизайн');
INSERT INTO "customer_contract" VALUES(8,'РА-008','2025-07-01',8,8,460000,8,'Учебный договор на два щита и дизайн');
INSERT INTO "customer_contract" VALUES(9,'РА-009','2025-03-01',9,9,480000,9,'Учебный договор на два щита и дизайн');
INSERT INTO "customer_contract" VALUES(10,'РА-010','2024-11-01',10,10,500000,10,'Учебный договор на два щита и дизайн');
INSERT INTO "customer_contract" VALUES(501,'ЛР5-501','2026-11-26',1,1,100000,1,'Демонстрация обновления снимка ЛР5');
INSERT INTO "customer_contract" VALUES(78001,'РА-2026-12','2026-12-01',1,1,500000,1,'Демонстрация приложения ЛР7–8');
CREATE TABLE department (
    department_id INTEGER PRIMARY KEY NOT NULL, -- ID структурного подразделения
    department_name TEXT NOT NULL, -- Наименование структурного подразделения
    CHECK (length(department_name) <= 200)
) STRICT;
INSERT INTO "department" VALUES(1,'Отдел продаж');
INSERT INTO "department" VALUES(2,'Отдел дизайна');
INSERT INTO "department" VALUES(3,'Бухгалтерия');
INSERT INTO "department" VALUES(4,'Юридический отдел');
INSERT INTO "department" VALUES(5,'Отдел маркетинга');
INSERT INTO "department" VALUES(6,'Производственный отдел');
INSERT INTO "department" VALUES(7,'Отдел размещения');
INSERT INTO "department" VALUES(8,'Кадровая служба');
INSERT INTO "department" VALUES(9,'ИТ-отдел');
INSERT INTO "department" VALUES(10,'Администрация');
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
INSERT INTO "design_work" VALUES(1,1,'Макет рекламы 01',11,3.0,30000,NULL);
INSERT INTO "design_work" VALUES(2,2,'Макет рекламы 02',12,4.0,30000,NULL);
INSERT INTO "design_work" VALUES(3,3,'Макет рекламы 03',13,5.0,30000,'2026-11-04');
INSERT INTO "design_work" VALUES(4,4,'Макет рекламы 04',14,6.0,30000,NULL);
INSERT INTO "design_work" VALUES(5,5,'Макет рекламы 05',15,2.0,30000,NULL);
INSERT INTO "design_work" VALUES(6,6,'Макет рекламы 06',16,3.0,30000,'2026-11-04');
INSERT INTO "design_work" VALUES(7,7,'Макет рекламы 07',17,4.0,30000,NULL);
INSERT INTO "design_work" VALUES(8,8,'Макет рекламы 08',18,5.0,30000,NULL);
INSERT INTO "design_work" VALUES(9,9,'Макет рекламы 09',19,6.0,30000,'2026-11-04');
INSERT INTO "design_work" VALUES(10,10,'Макет рекламы 10',20,2.0,30000,NULL);
INSERT INTO "design_work" VALUES(11,11,'Макет рекламы 11',11,3.0,30000,NULL);
INSERT INTO "design_work" VALUES(12,12,'Макет рекламы 12',12,4.0,30000,'2026-11-04');
INSERT INTO "design_work" VALUES(13,13,'Макет рекламы 13',13,5.0,30000,NULL);
INSERT INTO "design_work" VALUES(14,14,'Макет рекламы 14',14,6.0,30000,NULL);
INSERT INTO "design_work" VALUES(15,15,'Макет рекламы 15',15,2.0,30000,'2026-11-04');
INSERT INTO "design_work" VALUES(16,16,'Макет рекламы 16',16,3.0,30000,NULL);
INSERT INTO "design_work" VALUES(17,17,'Макет рекламы 17',17,4.0,30000,NULL);
INSERT INTO "design_work" VALUES(18,18,'Макет рекламы 18',18,5.0,30000,'2026-11-04');
INSERT INTO "design_work" VALUES(19,19,'Макет рекламы 19',19,6.0,30000,NULL);
INSERT INTO "design_work" VALUES(20,20,'Макет рекламы 20',20,2.0,30000,NULL);
INSERT INTO "design_work" VALUES(78001,78001,'Декабрьский рекламный макет',11,5.0,100000,NULL);
CREATE TABLE district (
    district_id INTEGER PRIMARY KEY NOT NULL, -- ID района
    district_name TEXT NOT NULL, -- Название района
    CHECK (length(district_name) <= 100)
) STRICT;
INSERT INTO "district" VALUES(1,'Центральный');
INSERT INTO "district" VALUES(2,'Железнодорожный');
INSERT INTO "district" VALUES(3,'Заельцовский');
INSERT INTO "district" VALUES(4,'Дзержинский');
INSERT INTO "district" VALUES(5,'Калининский');
INSERT INTO "district" VALUES(6,'Кировский');
INSERT INTO "district" VALUES(7,'Ленинский');
INSERT INTO "district" VALUES(8,'Октябрьский');
INSERT INTO "district" VALUES(9,'Первомайский');
INSERT INTO "district" VALUES(10,'Советский');
CREATE TABLE document_type (
    document_type_id INTEGER PRIMARY KEY NOT NULL, -- ID вида документа
    document_type_name TEXT NOT NULL UNIQUE, -- Наименование вида документа
    CHECK (length(document_type_name) <= 100)
) STRICT;
INSERT INTO "document_type" VALUES(1,'Приказ о приёме');
INSERT INTO "document_type" VALUES(2,'Приказ о переводе');
INSERT INTO "document_type" VALUES(3,'Приказ об увольнении');
INSERT INTO "document_type" VALUES(4,'Распоряжение');
INSERT INTO "document_type" VALUES(5,'Трудовой договор');
INSERT INTO "document_type" VALUES(6,'Дополнительное соглашение');
INSERT INTO "document_type" VALUES(7,'Заявление');
INSERT INTO "document_type" VALUES(8,'Служебная записка');
INSERT INTO "document_type" VALUES(9,'Решение руководителя');
INSERT INTO "document_type" VALUES(10,'Акт');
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
INSERT INTO "employee" VALUES(1,'Иванов Андрей Сергеевич','М','1981-05-02',1,'д. 1, кв. 11',25,NULL,1,1);
INSERT INTO "employee" VALUES(2,'Петров Павел Игоревич','М','1982-05-03',2,'д. 2, кв. 12',26,NULL,2,2);
INSERT INTO "employee" VALUES(3,'Сидоров Денис Олегович','М','1983-05-04',3,'д. 3, кв. 13',27,NULL,3,3);
INSERT INTO "employee" VALUES(4,'Орлов Илья Андреевич','М','1984-05-05',4,'д. 4, кв. 14',28,NULL,4,4);
INSERT INTO "employee" VALUES(5,'Соколов Максим Юрьевич','М','1985-05-06',5,'д. 5, кв. 15',29,NULL,5,5);
INSERT INTO "employee" VALUES(6,'Морозов Роман Петрович','М','1986-05-07',6,'д. 6, кв. 16',30,NULL,6,6);
INSERT INTO "employee" VALUES(7,'Волков Артём Викторович','М','1987-05-08',7,'д. 7, кв. 17',31,NULL,7,7);
INSERT INTO "employee" VALUES(8,'Зайцев Антон Николаевич','М','1988-05-09',8,'д. 8, кв. 18',32,NULL,8,8);
INSERT INTO "employee" VALUES(9,'Белов Кирилл Алексеевич','М','1989-05-10',9,'д. 9, кв. 19',33,NULL,9,9);
INSERT INTO "employee" VALUES(10,'Козлов Олег Михайлович','М','1990-05-11',10,'д. 10, кв. 20',34,NULL,10,10);
INSERT INTO "employee" VALUES(11,'Смирнова Анна Игоревна','Ж','1991-05-12',1,'д. 11, кв. 21',35,NULL,1,1);
INSERT INTO "employee" VALUES(12,'Кузнецова Мария Сергеевна','Ж','1992-05-13',2,'д. 12, кв. 22',36,NULL,2,2);
INSERT INTO "employee" VALUES(13,'Попова Дарья Олеговна','Ж','1993-05-14',3,'д. 13, кв. 23',37,NULL,3,3);
INSERT INTO "employee" VALUES(14,'Васильева Елена Павловна','Ж','1994-05-15',4,'д. 14, кв. 24',38,NULL,4,4);
INSERT INTO "employee" VALUES(15,'Новикова Ольга Андреевна','Ж','1995-05-16',5,'д. 15, кв. 25',39,NULL,5,5);
INSERT INTO "employee" VALUES(16,'Фёдорова Алина Викторовна','Ж','1996-05-17',6,'д. 16, кв. 26',40,NULL,6,6);
INSERT INTO "employee" VALUES(17,'Михайлова Ирина Юрьевна','Ж','1997-05-18',7,'д. 17, кв. 27',41,NULL,7,7);
INSERT INTO "employee" VALUES(18,'Алексеева Софья Романовна','Ж','1998-05-19',8,'д. 18, кв. 28',42,NULL,8,8);
INSERT INTO "employee" VALUES(19,'Макарова Полина Денисовна','Ж','1999-05-20',9,'д. 19, кв. 29',43,NULL,9,9);
INSERT INTO "employee" VALUES(20,'Павлова Ксения Ильинична','Ж','1980-05-21',10,'д. 20, кв. 30',44,NULL,10,10);
INSERT INTO "employee" VALUES(21,'Егоров Николай Петрович','М','1981-05-22',1,'д. 21, кв. 31',45,1,1,1);
INSERT INTO "employee" VALUES(22,'Захаров Юрий Олегович','М','1982-05-23',2,'д. 22, кв. 32',46,2,2,2);
INSERT INTO "employee" VALUES(23,'Романов Алексей Игоревич','М','1983-05-24',3,'д. 23, кв. 33',47,3,3,3);
CREATE TABLE job_position (
    position_id INTEGER PRIMARY KEY NOT NULL, -- ID должности
    okpdtr_code TEXT NOT NULL UNIQUE, -- Код по ОК 016-2025
    position_name TEXT NOT NULL, -- Наименование должности
    CHECK (length(okpdtr_code) <= 10),
    CHECK (length(position_name) <= 200)
) STRICT;
INSERT INTO "job_position" VALUES(1,'202091','Менеджер по рекламе');
INSERT INTO "job_position" VALUES(2,'200678','Графический дизайнер');
INSERT INTO "job_position" VALUES(3,'200202','Бухгалтер (высшей квалификации)');
INSERT INTO "job_position" VALUES(4,'204270','Экономист');
INSERT INTO "job_position" VALUES(5,'204335','Юрисконсульт (высшей квалификации)');
INSERT INTO "job_position" VALUES(6,'201908','Маркетолог');
INSERT INTO "job_position" VALUES(7,'201541','Инженер-программист');
INSERT INTO "job_position" VALUES(8,'200036','Административный секретарь');
INSERT INTO "job_position" VALUES(9,'201294','Инженер');
INSERT INTO "job_position" VALUES(10,'200196','Бренд-менеджер');
CREATE TABLE legal_form (
    legal_form_id INTEGER PRIMARY KEY NOT NULL, -- ID организационно-правовой формы
    okopf_code TEXT NOT NULL UNIQUE, -- Код по ОК 028-2012
    abbreviation TEXT NOT NULL, -- Аббревиатура
    form_name TEXT NOT NULL, -- Наименование организационно-правовой формы
    CHECK (length(okopf_code) <= 10),
    CHECK (length(abbreviation) <= 30),
    CHECK (length(form_name) <= 300)
) STRICT;
INSERT INTO "legal_form" VALUES(1,'12300','ООО','Общества с ограниченной ответственностью');
INSERT INTO "legal_form" VALUES(2,'12247','ПАО','Публичные акционерные общества');
INSERT INTO "legal_form" VALUES(3,'12267','НАО','Непубличные акционерные общества');
INSERT INTO "legal_form" VALUES(4,'50102','ИП','Индивидуальные предприниматели');
INSERT INTO "legal_form" VALUES(5,'14200','ПК','Производственные кооперативы (кроме сельскохозяйственных производственных кооперативов)');
INSERT INTO "legal_form" VALUES(6,'15300','КФХ','Крестьянские (фермерские) хозяйства');
INSERT INTO "legal_form" VALUES(7,'20104','КПК','Кредитные потребительские кооперативы');
INSERT INTO "legal_form" VALUES(8,'20105','КПКГ','Кредитные потребительские кооперативы граждан');
INSERT INTO "legal_form" VALUES(9,'20107','ПО','Потребительские общества');
INSERT INTO "legal_form" VALUES(10,'20108','ОВС','Общества взаимного страхования');
CREATE TABLE lr6_design_audit (
 audit_id INTEGER PRIMARY KEY,
 operation TEXT NOT NULL CHECK(operation IN ('INSERT','UPDATE','DELETE')),
 work_id INTEGER NOT NULL,
 work_name TEXT NOT NULL,
 old_cost INTEGER,
 new_cost INTEGER,
 changed_at TEXT NOT NULL DEFAULT (datetime('now'))
) STRICT;
INSERT INTO "lr6_design_audit" VALUES(1,'INSERT',78001,'Декабрьский рекламный макет',NULL,100000,'2026-12-05 18:07:31');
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
INSERT INTO "lr6_menu" VALUES(0,NULL,'Служебный корень',NULL,NULL,0);
INSERT INTO "lr6_menu" VALUES(1,200,'Клиенты','Agency.Operations.dll','OpenClients',1);
INSERT INTO "lr6_menu" VALUES(2,200,'Контакты','Agency.Operations.dll','OpenContacts',2);
INSERT INTO "lr6_menu" VALUES(3,200,'Договоры','Agency.Operations.dll','OpenContracts',3);
INSERT INTO "lr6_menu" VALUES(4,200,'Рекламные щиты','Agency.Operations.dll','OpenBillboards',4);
INSERT INTO "lr6_menu" VALUES(5,200,'Работы по дизайну','Agency.Operations.dll','OpenDesignWorks',5);
INSERT INTO "lr6_menu" VALUES(6,200,'Платежи','Agency.Operations.dll','OpenPayments',6);
INSERT INTO "lr6_menu" VALUES(7,200,'Сотрудники','Agency.Operations.dll','OpenEmployees',7);
INSERT INTO "lr6_menu" VALUES(8,200,'Кадровые события','Agency.Operations.dll','OpenPersonnelEvents',8);
INSERT INTO "lr6_menu" VALUES(9,200,'Договоры с владельцами','Agency.Operations.dll','OpenOwnerContracts',9);
INSERT INTO "lr6_menu" VALUES(10,200,'Закрепление менеджеров','Agency.Operations.dll','OpenManagerDistricts',10);
INSERT INTO "lr6_menu" VALUES(11,200,'Позиции договоров','Agency.Operations.dll','OpenContractItems',11);
INSERT INTO "lr6_menu" VALUES(12,200,'Владельцы мест установки','Agency.Operations.dll','OpenOwners',12);
INSERT INTO "lr6_menu" VALUES(20,100,'Банки','Agency.References.dll','OpenBanks',1);
INSERT INTO "lr6_menu" VALUES(21,100,'Типы щитов','Agency.References.dll','OpenBillboardTypes',2);
INSERT INTO "lr6_menu" VALUES(22,100,'Состояния щитов','Agency.References.dll','OpenBillboardStates',3);
INSERT INTO "lr6_menu" VALUES(23,100,'Районы','Agency.References.dll','OpenDistricts',4);
INSERT INTO "lr6_menu" VALUES(24,100,'Улицы','Agency.References.dll','OpenStreets',5);
INSERT INTO "lr6_menu" VALUES(25,100,'Организационно-правовые формы','Agency.References.dll','OpenLegalForms',6);
INSERT INTO "lr6_menu" VALUES(26,100,'Статусы клиентов','Agency.References.dll','OpenClientStatuses',7);
INSERT INTO "lr6_menu" VALUES(27,100,'Результаты контактов','Agency.References.dll','OpenContactResults',8);
INSERT INTO "lr6_menu" VALUES(28,100,'Виды оплаты','Agency.References.dll','OpenPaymentKinds',9);
INSERT INTO "lr6_menu" VALUES(29,100,'Должности','Agency.References.dll','OpenPositions',10);
INSERT INTO "lr6_menu" VALUES(30,100,'Профессии','Agency.References.dll','OpenProfessions',11);
INSERT INTO "lr6_menu" VALUES(31,100,'Специальности','Agency.References.dll','OpenSpecialties',12);
INSERT INTO "lr6_menu" VALUES(32,100,'Квалификации','Agency.References.dll','OpenQualifications',13);
INSERT INTO "lr6_menu" VALUES(33,100,'Подразделения','Agency.References.dll','OpenDepartments',14);
INSERT INTO "lr6_menu" VALUES(34,100,'Кадровые мероприятия','Agency.References.dll','OpenPersonnelEventTypes',15);
INSERT INTO "lr6_menu" VALUES(35,100,'Виды документов','Agency.References.dll','OpenDocumentTypes',16);
INSERT INTO "lr6_menu" VALUES(50,300,'Свободные щиты','Agency.Reports.dll','ShowFreeBillboards',1);
INSERT INTO "lr6_menu" VALUES(51,300,'Нарушения оплаты','Agency.Reports.dll','ShowPaymentViolations',2);
INSERT INTO "lr6_menu" VALUES(52,300,'Статистика клиентов','Agency.Reports.dll','ShowClientStatistics',3);
INSERT INTO "lr6_menu" VALUES(53,300,'Договоры текущего месяца','Agency.Reports.dll','ShowCurrentContracts',4);
INSERT INTO "lr6_menu" VALUES(54,300,'Динамика договоров','Agency.Reports.dll','ShowContractDynamics',5);
INSERT INTO "lr6_menu" VALUES(55,300,'События менеджеров','Agency.Reports.dll','ShowManagerEvents',6);
INSERT INTO "lr6_menu" VALUES(56,300,'Незавершённый дизайн','Agency.Reports.dll','ShowUnfinishedDesign',7);
INSERT INTO "lr6_menu" VALUES(70,400,'Настройка','Agency.Settings.dll','OpenSettings',1);
INSERT INTO "lr6_menu" VALUES(71,400,'Сменить пароль','Agency.Settings.dll','ChangePassword',2);
INSERT INTO "lr6_menu" VALUES(80,500,'Содержание','Agency.Help.dll','ShowContents',1);
INSERT INTO "lr6_menu" VALUES(81,500,'О программе','Agency.Help.dll','ShowAbout',2);
INSERT INTO "lr6_menu" VALUES(100,0,'Справочники',NULL,NULL,1);
INSERT INTO "lr6_menu" VALUES(200,0,'Операции',NULL,NULL,2);
INSERT INTO "lr6_menu" VALUES(300,0,'Документы',NULL,NULL,3);
INSERT INTO "lr6_menu" VALUES(400,0,'Разное',NULL,NULL,4);
INSERT INTO "lr6_menu" VALUES(500,0,'Справка',NULL,NULL,5);
CREATE TABLE lr6_permissions (
 user_id INTEGER NOT NULL REFERENCES lr6_users(user_id),
 menu_item_id INTEGER NOT NULL REFERENCES lr6_menu(menu_item_id),
 r INTEGER NOT NULL CHECK(r IN(0,1)),
 w INTEGER NOT NULL CHECK(w IN(0,1)),
 e INTEGER NOT NULL CHECK(e IN(0,1)),
 d INTEGER NOT NULL CHECK(d IN(0,1)),
 PRIMARY KEY(user_id,menu_item_id)
) STRICT;
INSERT INTO "lr6_permissions" VALUES(1,1,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,2,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,3,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,4,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,5,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,6,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,7,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,8,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,9,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,10,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,11,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,20,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,21,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,22,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,23,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,24,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,25,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,26,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,27,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,28,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,29,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,30,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,31,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,32,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,33,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,34,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,35,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,50,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,51,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,52,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,53,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,54,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,55,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,56,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,70,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,71,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,80,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(1,81,1,1,1,1);
INSERT INTO "lr6_permissions" VALUES(2,1,1,1,1,0);
INSERT INTO "lr6_permissions" VALUES(2,2,1,1,1,0);
INSERT INTO "lr6_permissions" VALUES(2,3,1,1,1,0);
INSERT INTO "lr6_permissions" VALUES(2,4,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(3,1,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(3,2,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(3,3,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(3,4,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(4,5,1,0,1,0);
INSERT INTO "lr6_permissions" VALUES(2,71,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(2,80,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(2,81,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(3,71,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(3,80,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(3,81,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(4,71,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(4,80,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(4,81,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(2,50,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(2,51,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(2,52,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(2,53,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(2,54,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(2,55,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(2,56,1,0,0,0);
INSERT INTO "lr6_permissions" VALUES(1,12,1,1,1,1);
CREATE TABLE lr6_users (
 user_id INTEGER PRIMARY KEY,
 login TEXT NOT NULL UNIQUE,
 password TEXT NOT NULL CHECK(length(password)=64)
) STRICT;
INSERT INTO "lr6_users" VALUES(1,'user01','a2fe121620c72cf2ceb0780753168023e0f7d856e59b395f185cbff477a88afa');
INSERT INTO "lr6_users" VALUES(2,'user02','eab5551936dd0ac75b9daf051d453f1af42a1c4dca04a7df2345708e3a70fbbb');
INSERT INTO "lr6_users" VALUES(3,'user03','53e1b04b429b4497cb54d4d83eb562ba633e1c7fa18c8da0df97fee959118a70');
INSERT INTO "lr6_users" VALUES(4,'user04','596bb4106fd72d093fae437e6b546b83c51a3d8e2fd8c6fe9e4793f62e920a7b');
CREATE TABLE lr78_password_params(user_id INTEGER PRIMARY KEY REFERENCES lr6_users(user_id),salt TEXT NOT NULL,iterations INTEGER NOT NULL CHECK(iterations>=100000)) STRICT;
CREATE TABLE lr78_user_employee(user_id INTEGER PRIMARY KEY REFERENCES lr6_users(user_id),employee_id INTEGER NOT NULL REFERENCES employee(employee_id)) STRICT;
INSERT INTO "lr78_user_employee" VALUES(2,1);
INSERT INTO "lr78_user_employee" VALUES(4,11);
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
INSERT INTO "manager_district" VALUES(1,1);
INSERT INTO "manager_district" VALUES(2,2);
INSERT INTO "manager_district" VALUES(3,3);
INSERT INTO "manager_district" VALUES(4,4);
INSERT INTO "manager_district" VALUES(5,5);
INSERT INTO "manager_district" VALUES(6,6);
INSERT INTO "manager_district" VALUES(7,7);
INSERT INTO "manager_district" VALUES(8,8);
INSERT INTO "manager_district" VALUES(9,9);
INSERT INTO "manager_district" VALUES(10,10);
CREATE TABLE mv_contract_monthly (
    month TEXT PRIMARY KEY NOT NULL,
    contract_count INTEGER NOT NULL CHECK(contract_count>=0),
    total_cost_kopecks INTEGER NOT NULL CHECK(total_cost_kopecks>=0)
) STRICT;
INSERT INTO "mv_contract_monthly" VALUES('2024-11',1,500000);
INSERT INTO "mv_contract_monthly" VALUES('2025-03',1,480000);
INSERT INTO "mv_contract_monthly" VALUES('2025-07',1,460000);
INSERT INTO "mv_contract_monthly" VALUES('2025-11',1,440000);
INSERT INTO "mv_contract_monthly" VALUES('2026-03',1,420000);
INSERT INTO "mv_contract_monthly" VALUES('2026-07',1,400000);
INSERT INTO "mv_contract_monthly" VALUES('2026-11',5,1500000);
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
INSERT INTO "owner_contract" VALUES(1,'documents/owner-01.pdf',1,'2021-11-05','2031-11-05');
INSERT INTO "owner_contract" VALUES(2,'documents/owner-02.pdf',2,'2021-11-05','2031-11-05');
INSERT INTO "owner_contract" VALUES(3,'documents/owner-03.pdf',3,'2021-11-05','2031-11-05');
INSERT INTO "owner_contract" VALUES(4,'documents/owner-04.pdf',4,'2021-11-05','2031-11-05');
INSERT INTO "owner_contract" VALUES(5,'documents/owner-05.pdf',5,'2021-11-05','2031-11-05');
INSERT INTO "owner_contract" VALUES(6,'documents/owner-06.pdf',6,'2021-11-05','2031-11-05');
INSERT INTO "owner_contract" VALUES(7,'documents/owner-07.pdf',7,'2021-11-05','2031-11-05');
INSERT INTO "owner_contract" VALUES(8,'documents/owner-08.pdf',8,'2021-11-05','2031-11-05');
INSERT INTO "owner_contract" VALUES(9,'documents/owner-09.pdf',9,'2021-11-05','2031-11-05');
INSERT INTO "owner_contract" VALUES(10,'documents/owner-10.pdf',10,'2021-11-05','2031-11-05');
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
INSERT INTO "payment" VALUES(1,1,'2026-11-01',80000,'2026-11-01',80000);
INSERT INTO "payment" VALUES(2,1,'2026-11-08',80000,NULL,0);
INSERT INTO "payment" VALUES(3,1,'2026-11-15',80000,NULL,0);
INSERT INTO "payment" VALUES(4,1,'2026-11-22',80000,NULL,0);
INSERT INTO "payment" VALUES(5,2,'2026-11-01',85000,'2026-11-01',85000);
INSERT INTO "payment" VALUES(6,2,'2026-11-08',85000,NULL,0);
INSERT INTO "payment" VALUES(7,2,'2026-11-15',85000,NULL,0);
INSERT INTO "payment" VALUES(8,2,'2026-11-22',85000,NULL,0);
INSERT INTO "payment" VALUES(9,3,'2026-11-01',90000,'2026-11-01',90000);
INSERT INTO "payment" VALUES(10,3,'2026-11-08',90000,NULL,0);
INSERT INTO "payment" VALUES(11,3,'2026-11-15',90000,NULL,0);
INSERT INTO "payment" VALUES(12,3,'2026-11-22',90000,NULL,0);
INSERT INTO "payment" VALUES(13,4,'2026-11-01',95000,'2026-11-01',95000);
INSERT INTO "payment" VALUES(14,4,'2026-11-08',95000,NULL,0);
INSERT INTO "payment" VALUES(15,4,'2026-11-15',95000,NULL,0);
INSERT INTO "payment" VALUES(16,4,'2026-11-22',95000,NULL,0);
INSERT INTO "payment" VALUES(17,5,'2026-07-01',100000,'2026-07-01',100000);
INSERT INTO "payment" VALUES(18,5,'2026-07-08',100000,'2026-07-11',100000);
INSERT INTO "payment" VALUES(19,5,'2026-07-15',100000,NULL,50000);
INSERT INTO "payment" VALUES(20,5,'2026-07-22',100000,NULL,0);
INSERT INTO "payment" VALUES(21,6,'2026-03-01',105000,'2026-03-01',105000);
INSERT INTO "payment" VALUES(22,6,'2026-03-08',105000,'2026-03-11',105000);
INSERT INTO "payment" VALUES(23,6,'2026-03-15',105000,NULL,52500);
INSERT INTO "payment" VALUES(24,6,'2026-03-22',105000,NULL,0);
INSERT INTO "payment" VALUES(25,7,'2025-11-01',110000,'2025-11-01',110000);
INSERT INTO "payment" VALUES(26,7,'2025-11-08',110000,'2025-11-11',110000);
INSERT INTO "payment" VALUES(27,7,'2025-11-15',110000,NULL,55000);
INSERT INTO "payment" VALUES(28,7,'2025-11-22',110000,NULL,0);
INSERT INTO "payment" VALUES(29,8,'2025-07-01',115000,'2025-07-01',115000);
INSERT INTO "payment" VALUES(30,8,'2025-07-08',115000,'2025-07-11',115000);
INSERT INTO "payment" VALUES(31,8,'2025-07-15',115000,NULL,57500);
INSERT INTO "payment" VALUES(32,8,'2025-07-22',115000,NULL,0);
INSERT INTO "payment" VALUES(33,9,'2025-03-01',120000,'2025-03-01',120000);
INSERT INTO "payment" VALUES(34,9,'2025-03-08',120000,'2025-03-11',120000);
INSERT INTO "payment" VALUES(35,9,'2025-03-15',120000,NULL,60000);
INSERT INTO "payment" VALUES(36,9,'2025-03-22',120000,NULL,0);
INSERT INTO "payment" VALUES(37,10,'2024-11-01',125000,'2024-11-01',125000);
INSERT INTO "payment" VALUES(38,10,'2024-11-08',125000,'2024-11-11',125000);
INSERT INTO "payment" VALUES(39,10,'2024-11-15',125000,NULL,62500);
INSERT INTO "payment" VALUES(40,10,'2024-11-22',125000,NULL,0);
INSERT INTO "payment" VALUES(501,501,'2026-12-26',100000,NULL,0);
INSERT INTO "payment" VALUES(78001,78001,'2026-12-02',500000,NULL,0);
CREATE TABLE payment_type (
    payment_type_id INTEGER PRIMARY KEY NOT NULL, -- ID вида оплаты
    payment_type_name TEXT NOT NULL UNIQUE, -- Наименование вида оплаты
    CHECK (length(payment_type_name) <= 100)
) STRICT;
INSERT INTO "payment_type" VALUES(1,'еженедельная');
INSERT INTO "payment_type" VALUES(2,'ежемесячная');
INSERT INTO "payment_type" VALUES(3,'ежедневная');
INSERT INTO "payment_type" VALUES(4,'раз в две недели');
INSERT INTO "payment_type" VALUES(5,'раз в два месяца');
INSERT INTO "payment_type" VALUES(6,'ежеквартальная');
INSERT INTO "payment_type" VALUES(7,'раз в четыре месяца');
INSERT INTO "payment_type" VALUES(8,'раз в полгода');
INSERT INTO "payment_type" VALUES(9,'ежегодная');
INSERT INTO "payment_type" VALUES(10,'единовременная');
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
INSERT INTO "personnel_event" VALUES(1,1,1,'2024-11-05','Рекламное агентство',1,1,1,'2024-11-05','ПР-001',NULL);
INSERT INTO "personnel_event" VALUES(2,2,1,'2024-11-05','Рекламное агентство',1,1,1,'2024-11-05','ПР-002',NULL);
INSERT INTO "personnel_event" VALUES(3,3,1,'2024-11-05','Рекламное агентство',1,1,1,'2024-11-05','ПР-003',NULL);
INSERT INTO "personnel_event" VALUES(4,4,1,'2024-11-05','Рекламное агентство',1,1,1,'2024-11-05','ПР-004',NULL);
INSERT INTO "personnel_event" VALUES(5,5,1,'2024-11-05','Рекламное агентство',1,1,1,'2024-11-05','ПР-005',NULL);
INSERT INTO "personnel_event" VALUES(6,6,1,'2024-11-05','Рекламное агентство',1,1,1,'2024-11-05','ПР-006',NULL);
INSERT INTO "personnel_event" VALUES(7,7,1,'2024-11-05','Рекламное агентство',1,1,1,'2024-11-05','ПР-007',NULL);
INSERT INTO "personnel_event" VALUES(8,8,1,'2024-11-05','Рекламное агентство',1,1,1,'2024-11-05','ПР-008',NULL);
INSERT INTO "personnel_event" VALUES(9,9,1,'2024-11-05','Рекламное агентство',1,1,1,'2024-11-05','ПР-009',NULL);
INSERT INTO "personnel_event" VALUES(10,10,1,'2024-11-05','Рекламное агентство',1,1,1,'2024-11-05','ПР-010',NULL);
INSERT INTO "personnel_event" VALUES(11,11,1,'2024-11-05','Рекламное агентство',2,2,1,'2024-11-05','ПР-011',NULL);
INSERT INTO "personnel_event" VALUES(12,12,1,'2024-11-05','Рекламное агентство',2,2,1,'2024-11-05','ПР-012',NULL);
INSERT INTO "personnel_event" VALUES(13,13,1,'2024-11-05','Рекламное агентство',2,2,1,'2024-11-05','ПР-013',NULL);
INSERT INTO "personnel_event" VALUES(14,14,1,'2024-11-05','Рекламное агентство',2,2,1,'2024-11-05','ПР-014',NULL);
INSERT INTO "personnel_event" VALUES(15,15,1,'2024-11-05','Рекламное агентство',2,2,1,'2024-11-05','ПР-015',NULL);
INSERT INTO "personnel_event" VALUES(16,16,1,'2024-11-05','Рекламное агентство',2,2,1,'2024-11-05','ПР-016',NULL);
INSERT INTO "personnel_event" VALUES(17,17,1,'2024-11-05','Рекламное агентство',2,2,1,'2024-11-05','ПР-017',NULL);
INSERT INTO "personnel_event" VALUES(18,18,1,'2024-11-05','Рекламное агентство',2,2,1,'2024-11-05','ПР-018',NULL);
INSERT INTO "personnel_event" VALUES(19,19,1,'2024-11-05','Рекламное агентство',2,2,1,'2024-11-05','ПР-019',NULL);
INSERT INTO "personnel_event" VALUES(20,20,1,'2024-11-05','Рекламное агентство',2,2,1,'2024-11-05','ПР-020',NULL);
INSERT INTO "personnel_event" VALUES(21,21,1,'2024-11-05','Рекламное агентство',3,3,1,'2024-11-05','ПР-021',NULL);
INSERT INTO "personnel_event" VALUES(22,22,1,'2024-11-05','Рекламное агентство',4,3,1,'2024-11-05','ПР-022',NULL);
INSERT INTO "personnel_event" VALUES(23,23,1,'2024-11-05','Рекламное агентство',5,3,1,'2024-11-05','ПР-023',NULL);
INSERT INTO "personnel_event" VALUES(24,1,3,'2025-11-05','Рекламное агентство',1,1,2,'2025-11-05','ПЕ-001',NULL);
INSERT INTO "personnel_event" VALUES(25,2,3,'2025-11-05','Рекламное агентство',1,1,2,'2025-11-05','ПЕ-002',NULL);
INSERT INTO "personnel_event" VALUES(26,3,3,'2025-11-05','Рекламное агентство',1,1,2,'2025-11-05','ПЕ-003',NULL);
INSERT INTO "personnel_event" VALUES(27,4,3,'2025-11-05','Рекламное агентство',1,1,2,'2025-11-05','ПЕ-004',NULL);
INSERT INTO "personnel_event" VALUES(28,5,3,'2025-11-05','Рекламное агентство',1,1,2,'2025-11-05','ПЕ-005',NULL);
INSERT INTO "personnel_event" VALUES(29,6,3,'2025-11-05','Рекламное агентство',1,1,2,'2025-11-05','ПЕ-006',NULL);
INSERT INTO "personnel_event" VALUES(30,7,3,'2025-11-05','Рекламное агентство',1,1,2,'2025-11-05','ПЕ-007',NULL);
INSERT INTO "personnel_event" VALUES(31,8,3,'2025-11-05','Рекламное агентство',1,1,2,'2025-11-05','ПЕ-008',NULL);
INSERT INTO "personnel_event" VALUES(32,9,3,'2025-11-05','Рекламное агентство',1,1,2,'2025-11-05','ПЕ-009',NULL);
INSERT INTO "personnel_event" VALUES(33,10,3,'2025-11-05','Рекламное агентство',1,1,2,'2025-11-05','ПЕ-010',NULL);
INSERT INTO "personnel_event" VALUES(34,21,2,'2026-05-05','Рекламное агентство',3,3,3,'2026-05-05','УВ-021','По инициативе работника');
INSERT INTO "personnel_event" VALUES(35,22,2,'2026-05-05','Рекламное агентство',4,3,3,'2026-05-05','УВ-022','По инициативе работника');
INSERT INTO "personnel_event" VALUES(36,23,2,'2026-05-05','Рекламное агентство',5,3,3,'2026-05-05','УВ-023','По инициативе работника');
CREATE TABLE personnel_event_type (
    event_type_id INTEGER PRIMARY KEY NOT NULL, -- ID вида кадрового мероприятия
    event_type_name TEXT NOT NULL UNIQUE, -- Наименование вида кадрового мероприятия
    CHECK (length(event_type_name) <= 50),
    CHECK(event_type_name IN ('приём','увольнение','перевод'))
) STRICT;
INSERT INTO "personnel_event_type" VALUES(1,'приём');
INSERT INTO "personnel_event_type" VALUES(2,'увольнение');
INSERT INTO "personnel_event_type" VALUES(3,'перевод');
CREATE TABLE profession (
    profession_id INTEGER PRIMARY KEY NOT NULL, -- ID профессии
    okpdtr_code TEXT NOT NULL UNIQUE, -- Код по ОК 016-2025
    profession_name TEXT NOT NULL, -- Наименование профессии
    CHECK (length(okpdtr_code) <= 10),
    CHECK (length(profession_name) <= 200)
) STRICT;
INSERT INTO "profession" VALUES(1,'100817','Водитель автомобиля');
INSERT INTO "profession" VALUES(2,'101009','Грузчик');
INSERT INTO "profession" VALUES(3,'102028','Макетчик художественных макетов');
INSERT INTO "profession" VALUES(4,'102029','Маляр');
INSERT INTO "profession" VALUES(5,'103264','Оператор печатного оборудования');
INSERT INTO "profession" VALUES(6,'103668','Переплетчик');
INSERT INTO "profession" VALUES(7,'104749','Слесарь-ремонтник');
INSERT INTO "profession" VALUES(8,'105149','Уборщик производственных и служебных помещений');
INSERT INTO "profession" VALUES(9,'105534','Электромонтер по ремонту и обслуживанию электрооборудования');
INSERT INTO "profession" VALUES(10,'102632','Монтажник наружных трубопроводов');
CREATE TABLE qualification (
    qualification_id INTEGER PRIMARY KEY NOT NULL, -- ID квалификации
    qualification_name TEXT NOT NULL, -- Наименование квалификации
    CHECK (length(qualification_name) <= 200)
) STRICT;
INSERT INTO "qualification" VALUES(1,'1-й разряд');
INSERT INTO "qualification" VALUES(2,'2-й разряд');
INSERT INTO "qualification" VALUES(3,'3-й разряд');
INSERT INTO "qualification" VALUES(4,'4-й разряд');
INSERT INTO "qualification" VALUES(5,'5-й разряд');
INSERT INTO "qualification" VALUES(6,'6-й разряд');
INSERT INTO "qualification" VALUES(7,'Без категории');
INSERT INTO "qualification" VALUES(8,'Вторая категория');
INSERT INTO "qualification" VALUES(9,'Первая категория');
INSERT INTO "qualification" VALUES(10,'Высшая категория');
CREATE TABLE site_owner (
    owner_id INTEGER PRIMARY KEY NOT NULL, -- ID владельца
    owner_name TEXT NOT NULL, -- ФИО или наименование владельца
    CHECK (length(owner_name) <= 300)
) STRICT;
INSERT INTO "site_owner" VALUES(1,'Учебный владелец площадки 01');
INSERT INTO "site_owner" VALUES(2,'Учебный владелец площадки 02');
INSERT INTO "site_owner" VALUES(3,'Учебный владелец площадки 03');
INSERT INTO "site_owner" VALUES(4,'Учебный владелец площадки 04');
INSERT INTO "site_owner" VALUES(5,'Учебный владелец площадки 05');
INSERT INTO "site_owner" VALUES(6,'Учебный владелец площадки 06');
INSERT INTO "site_owner" VALUES(7,'Учебный владелец площадки 07');
INSERT INTO "site_owner" VALUES(8,'Учебный владелец площадки 08');
INSERT INTO "site_owner" VALUES(9,'Учебный владелец площадки 09');
INSERT INTO "site_owner" VALUES(10,'Учебный владелец площадки 10');
CREATE TABLE specialty (
    specialty_id INTEGER PRIMARY KEY NOT NULL, -- ID специальности
    specialty_name TEXT NOT NULL, -- Наименование специальности
    CHECK (length(specialty_name) <= 200)
) STRICT;
INSERT INTO "specialty" VALUES(1,'Реклама и связи с общественностью');
INSERT INTO "specialty" VALUES(2,'Дизайн');
INSERT INTO "specialty" VALUES(3,'Графический дизайн');
INSERT INTO "specialty" VALUES(4,'Прикладная информатика');
INSERT INTO "specialty" VALUES(5,'Маркетинг');
INSERT INTO "specialty" VALUES(6,'Экономика');
INSERT INTO "specialty" VALUES(7,'Менеджмент');
INSERT INTO "specialty" VALUES(8,'Юриспруденция');
INSERT INTO "specialty" VALUES(9,'Полиграфическое производство');
INSERT INTO "specialty" VALUES(10,'Строительство');
CREATE TABLE street (
    street_id INTEGER PRIMARY KEY NOT NULL, -- ID улицы
    street_name TEXT NOT NULL, -- Название улицы
    CHECK (length(street_name) <= 200)
) STRICT;
INSERT INTO "street" VALUES(1,'Красный проспект');
INSERT INTO "street" VALUES(2,'Ленина');
INSERT INTO "street" VALUES(3,'Гоголя');
INSERT INTO "street" VALUES(4,'Дуси Ковальчук');
INSERT INTO "street" VALUES(5,'Богдана Хмельницкого');
INSERT INTO "street" VALUES(6,'Станиславского');
INSERT INTO "street" VALUES(7,'Титова');
INSERT INTO "street" VALUES(8,'Большевистская');
INSERT INTO "street" VALUES(9,'Первомайская');
INSERT INTO "street" VALUES(10,'Ильича');
CREATE UNIQUE INDEX ux_billboard_type_type_id
ON billboard_type(type_id);
CREATE UNIQUE INDEX ux_billboard_type_type_name
ON billboard_type(type_name);
CREATE UNIQUE INDEX ux_billboard_state_state_id
ON billboard_state(state_id);
CREATE UNIQUE INDEX ux_billboard_state_state_name
ON billboard_state(state_name);
CREATE UNIQUE INDEX ux_district_district_id
ON district(district_id);
CREATE UNIQUE INDEX ux_street_street_id
ON street(street_id);
CREATE UNIQUE INDEX ux_site_owner_owner_id
ON site_owner(owner_id);
CREATE UNIQUE INDEX ux_legal_form_legal_form_id
ON legal_form(legal_form_id);
CREATE UNIQUE INDEX ux_legal_form_okopf_code
ON legal_form(okopf_code);
CREATE UNIQUE INDEX ux_bank_bank_id
ON bank(bank_id);
CREATE UNIQUE INDEX ux_client_status_status_id
ON client_status(status_id);
CREATE UNIQUE INDEX ux_client_status_status_name
ON client_status(status_name);
CREATE UNIQUE INDEX ux_contact_result_result_id
ON contact_result(result_id);
CREATE UNIQUE INDEX ux_contact_result_result_name
ON contact_result(result_name);
CREATE UNIQUE INDEX ux_payment_type_payment_type_id
ON payment_type(payment_type_id);
CREATE UNIQUE INDEX ux_payment_type_payment_type_name
ON payment_type(payment_type_name);
CREATE UNIQUE INDEX ux_job_position_position_id
ON job_position(position_id);
CREATE UNIQUE INDEX ux_job_position_okpdtr_code
ON job_position(okpdtr_code);
CREATE UNIQUE INDEX ux_profession_profession_id
ON profession(profession_id);
CREATE UNIQUE INDEX ux_profession_okpdtr_code
ON profession(okpdtr_code);
CREATE UNIQUE INDEX ux_specialty_specialty_id
ON specialty(specialty_id);
CREATE UNIQUE INDEX ux_qualification_qualification_id
ON qualification(qualification_id);
CREATE UNIQUE INDEX ux_department_department_id
ON department(department_id);
CREATE UNIQUE INDEX ux_personnel_event_type_event_type_id
ON personnel_event_type(event_type_id);
CREATE UNIQUE INDEX ux_personnel_event_type_event_type_name
ON personnel_event_type(event_type_name);
CREATE UNIQUE INDEX ux_document_type_document_type_id
ON document_type(document_type_id);
CREATE UNIQUE INDEX ux_document_type_document_type_name
ON document_type(document_type_name);
CREATE UNIQUE INDEX ux_owner_contract_owner_contract_id
ON owner_contract(owner_contract_id);
CREATE UNIQUE INDEX ux_owner_contract_document_uri
ON owner_contract(document_uri);
CREATE UNIQUE INDEX ux_employee_employee_id
ON employee(employee_id);
CREATE UNIQUE INDEX ux_billboard_registration_no
ON billboard(registration_no);
CREATE UNIQUE INDEX ux_client_client_id
ON client(client_id);
CREATE UNIQUE INDEX ux_client_bank_id_account_no
ON client(bank_id, account_no);
CREATE UNIQUE INDEX ux_client_tax_id
ON client(tax_id);
CREATE UNIQUE INDEX ux_personnel_event_event_id
ON personnel_event(event_id);
CREATE UNIQUE INDEX ux_manager_district_manager_id_district_id
ON manager_district(manager_id, district_id);
CREATE UNIQUE INDEX ux_contact_history_contact_id
ON contact_history(contact_id);
CREATE UNIQUE INDEX ux_customer_contract_contract_id
ON customer_contract(contract_id);
CREATE UNIQUE INDEX ux_customer_contract_contract_no
ON customer_contract(contract_no);
CREATE UNIQUE INDEX ux_contract_item_item_id
ON contract_item(item_id);
CREATE UNIQUE INDEX ux_payment_payment_id
ON payment(payment_id);
CREATE UNIQUE INDEX ux_design_work_work_id
ON design_work(work_id);
CREATE VIEW v_free_billboards AS
SELECT b.* FROM billboard b
WHERE b.state_id=(SELECT state_id FROM billboard_state
                  WHERE state_name='свободен')
  AND NOT EXISTS (SELECT 1 FROM contract_item i
      WHERE i.billboard_no=b.registration_no
      AND date('now','localtime') BETWEEN i.rent_from AND i.rent_to);
CREATE VIEW v_large_free_billboards AS
SELECT * FROM v_free_billboards WHERE usable_area>=18;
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
CREATE TRIGGER v_free_billboards_delete
INSTEAD OF DELETE ON v_free_billboards
BEGIN
    DELETE FROM billboard WHERE registration_no=OLD.registration_no;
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
CREATE TRIGGER v_large_free_billboards_delete
INSTEAD OF DELETE ON v_large_free_billboards
BEGIN
    DELETE FROM v_free_billboards WHERE registration_no=OLD.registration_no;
END;
CREATE VIEW v_contract_monthly AS
SELECT strftime('%Y-%m',signed_on) AS month,
       count(*) AS contract_count,
       sum(total_cost) AS total_cost_kopecks
FROM customer_contract GROUP BY strftime('%Y-%m',signed_on);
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
CREATE TRIGGER lr6_design_delete AFTER DELETE ON design_work
BEGIN
 INSERT INTO lr6_design_audit(operation,work_id,work_name,old_cost)
 VALUES('DELETE',OLD.work_id,OLD.work_name,OLD.work_cost);
END;
COMMIT;
PRAGMA foreign_keys=ON;
PRAGMA foreign_key_check;
