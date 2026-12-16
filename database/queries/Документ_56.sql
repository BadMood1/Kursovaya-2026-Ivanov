SELECT c.contract_no AS [Договор],i.billboard_no AS [Щит],count(*) AS [Незавершённых
    работ],sum(w.estimated_hours) AS [План, часов],sum(w.work_cost)/100.0 AS
    [Стоимость, руб.]
FROM design_work w
JOIN contract_item i USING(item_id)
JOIN customer_contract c USING(contract_id)
WHERE w.completed_on IS NULL AND 1=1 AND 1=1
GROUP BY c.contract_id,i.billboard_no
ORDER BY c.contract_no,i.billboard_no;
