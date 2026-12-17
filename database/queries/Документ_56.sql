-- NULL возвращает общий результат. Для персонального отбора укажите код сотрудника в VALUES.
WITH viewer(employee_id) AS (VALUES (NULL))
SELECT c.contract_no AS [Договор], i.billboard_no AS [Регистрационный номер щита],
       count(*) AS [Незавершённых работ], sum(w.estimated_hours) AS [План, часов],
       sum(w.work_cost) / 100.0 AS [Стоимость, руб.]
FROM design_work w
JOIN contract_item i USING(item_id)
JOIN customer_contract c USING(contract_id)
CROSS JOIN viewer v
WHERE w.completed_on IS NULL
  AND (v.employee_id IS NULL OR c.responsible_id = v.employee_id OR w.designer_id = v.employee_id)
GROUP BY c.contract_id,i.billboard_no
ORDER BY c.contract_no,i.billboard_no;
