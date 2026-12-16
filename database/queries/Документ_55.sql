SELECT cl.organization_name AS [Клиент],e.full_name AS [Менеджер],count(*) AS
    [Контактов],sum(CASE WHEN r.result_name='согласие' THEN 1 ELSE 0 END) AS
    [Согласий],sum(CASE WHEN r.result_name='отказ' THEN 1 ELSE 0 END) AS [Отказов]
FROM contact_history h
JOIN client cl USING(client_id)
JOIN employee e ON e.employee_id=h.manager_id
JOIN contact_result r USING(result_id)
WHERE h.contact_date BETWEEN '2026-01-01' AND '2026-12-31' AND 1=1
GROUP BY cl.client_id,e.employee_id
ORDER BY cl.organization_name;
