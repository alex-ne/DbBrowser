-- Описание к базе данных
SELECT 
	oid,
    datname AS database_name, 
    shobj_description(oid, 'pg_database') AS comment
FROM pg_database
WHERE datname = current_database(); -- для текущей БД

-- Описание схемы
SELECT 
	oid,
    nspname AS schema_name, 
    obj_description(oid, 'pg_namespace') AS comment
FROM pg_namespace
WHERE nspname = 'depositdata';

-- Описания к таблицам
SELECT 
	oid, 
	relname as table_name, 
	obj_description(oid) AS comment
FROM pg_class
WHERE relname = 'well';

-- Описания к таблицам, вьюшкам или партиционированным таблицам
SELECT
	oid,
    relname AS table_name, 
    obj_description(oid, 'pg_class') AS comment
FROM pg_class
WHERE relkind IN ('r', 'v', 'p') -- r = обычная таблица, v = view, p = партиционированная таблица
  AND relname = 'well';

-- Описания к столбцам
SELECT 
	a.attrelid as oid,
	a.attname AS column_name, 
	col_description(a.attrelid, a.attnum) AS comment,
	a.atttypid as type_id
FROM pg_class t
INNER JOIN pg_attribute a ON a.attrelid = t.oid
WHERE t.relname = 'well'
  AND a.attnum > 0
  AND NOT a.attisdropped;
  
-- Описание к функциям и к хранимым процедурам
SELECT 
	p.oid,
    p.proname AS name,
    pg_catalog.obj_description(p.oid, 'pg_proc') AS comment
FROM pg_proc p
JOIN pg_namespace n ON n.oid = p.pronamespace
WHERE p.proname = 'abs' 
  AND n.nspname = 'pg_catalog';
  
-- "Хищный" запрос комментария: для любых объектов
SELECT 
    n.nspname as schema,
    c.relname as object_name,
    CASE c.relkind 
        WHEN 'r' THEN 'таблица'
        WHEN 'v' THEN 'вью'
        WHEN 'p' THEN 'секция (родитель)'
        WHEN 'I' THEN 'секция (индекс)'
    END as type,
    d.description
FROM pg_description d
JOIN pg_class c ON c.oid = d.objoid
JOIN pg_namespace n ON n.oid = c.relnamespace
WHERE d.objsubid = 0

UNION ALL

-- Добавляем функции
SELECT n.nspname, p.proname, 'функция/процедура', d.description
FROM pg_description d
JOIN pg_proc p ON p.oid = d.objoid
JOIN pg_namespace n ON n.oid = p.pronamespace

UNION ALL

-- Добавляем схемы
SELECT null, n.nspname, 'схема', d.description
FROM pg_description d
JOIN pg_namespace n ON n.oid = d.objoid;
  
 








