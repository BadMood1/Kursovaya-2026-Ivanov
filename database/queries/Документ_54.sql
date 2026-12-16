SELECT strftime('%Y',c.signed_on) AS [Год],strftime('%m',c.signed_on) AS
    [Месяц],count(*) AS [Договоров],sum(c.total_cost)/100.0 AS [Стоимость, руб.]
FROM customer_contract c
WHERE c.signed_on BETWEEN '2026-01-01' AND '2026-12-31' AND 1=1
GROUP BY strftime('%Y-%m',c.signed_on)
ORDER BY strftime('%Y-%m',c.signed_on);
