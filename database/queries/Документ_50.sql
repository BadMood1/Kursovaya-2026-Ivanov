SELECT b.registration_no AS [Регистрационный номер щита], d.district_name AS [Район],
       st.street_name || ', ' || b.address_details AS [Адрес],
       b.location_description AS [Местоположение], b.usable_area AS [Площадь, м²]
FROM billboard b
JOIN district d USING(district_id)
JOIN street st USING(street_id)
JOIN billboard_state bs USING(state_id)
WHERE bs.state_name IN ('свободен', 'в аренде')
AND NOT EXISTS (
    SELECT 1
    FROM contract_item i
    WHERE i.billboard_no = b.registration_no
      AND i.rent_from <= '2026-12-31'
      AND i.rent_to >= '2026-12-01'
)
ORDER BY d.district_name,b.registration_no;
