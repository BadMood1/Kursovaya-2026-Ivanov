SELECT c.contract_no AS [Договор], cl.organization_name AS [Клиент],
       p.due_on AS [Срок оплаты], p.planned_amount / 100.0 AS [Начислено, руб.],
       p.paid_amount / 100.0 AS [Оплачено, руб.],
       (p.planned_amount - p.paid_amount) / 100.0 AS [Долг, руб.]
FROM payment p
JOIN customer_contract c USING(contract_id)
JOIN client cl USING(client_id)
WHERE p.due_on<='2026-12-31' AND p.paid_amount<p.planned_amount AND 1=1
ORDER BY p.due_on;
