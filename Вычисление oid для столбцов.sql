-- Вычисление oid для столбцов
SELECT 
	a.attrelid,
	a.attnum,
	md5(a.attrelid::text||a.attnum::text)::uuid as oid,
	a.attname AS column_name, 
	col_description(a.attrelid, a.attnum) AS comment,
	a.atttypid as type_id
FROM pg_class t
INNER JOIN pg_attribute a ON a.attrelid = t.oid
WHERE t.relname = 'well'
  AND a.attnum > 0
  AND NOT a.attisdropped;

  
