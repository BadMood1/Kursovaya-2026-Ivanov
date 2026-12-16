SELECT st.status_name AS [Статус],count(c.client_id) AS [Количество клиентов]
FROM client_status st
LEFT JOIN client c ON c.status_id=st.status_id AND 1=1
GROUP BY st.status_id,st.status_name
ORDER BY st.status_name;
