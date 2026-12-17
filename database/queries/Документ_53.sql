SELECT c.contract_no AS [Договор], c.signed_on AS [Дата подписания],
       cl.organization_name AS [Клиент], e.full_name AS [Ответственный],
       c.total_cost / 100.0 AS [Стоимость, руб.]
FROM customer_contract c
JOIN client cl USING(client_id)
JOIN employee e ON e.employee_id=c.responsible_id
WHERE strftime('%Y-%m',c.signed_on)=substr('2026-12-01',1,7) AND 1=1
ORDER BY c.signed_on;
