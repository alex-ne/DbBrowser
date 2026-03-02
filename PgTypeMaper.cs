using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoMap
{
    public enum CSharpType
    {
        Unknown,
        Int,
        Long,
        Short,
        Decimal,
        Double,
        Float,
        String,
        DateTimeOffset,
        DateTime,
        DateOnly,
        TimeSpan,
        Bool,
        Guid,
        ByteArray,
        JsonDoc,
        XmlDoc
    }
    public static class PgTypeMaper
    {
        public static CSharpType PostgresToCSharp(string postgresDataType)
        {
            CSharpType result = CSharpType.Unknown;
            if (string.IsNullOrWhiteSpace(postgresDataType))
                return result;

            switch (postgresDataType.ToLower())
            {
                // Целые числа
                case "smallint":
                    result = CSharpType.Short;
                    break;
                case
                "integer":
                    result = CSharpType.Int;
                    break;
                case "bigint":
                    result = CSharpType.Long;
                    break;
                // Числа с плавающей точкой и точные числа
                case "numeric":
                case "decimal":
                case "money":
                    result = CSharpType.Decimal;
                    break;
                case "double precision":
                    result = CSharpType.Double;
                    break;
                case "real":
                    result = CSharpType.Float;
                    break;
                // Текстовые типы
                case "text":
                case "character varying":
                case "character":
                    result = CSharpType.String;
                    break;
                case "json":
                case "jsonb":
                    result = CSharpType.JsonDoc;
                    break;
                case "xml":
                    result = CSharpType.XmlDoc;
                    break;
                // Логический тип
                case "boolean":
                    result = CSharpType.Bool;
                    break;
                // Дата и время
                case "timestamp with time zone":
                    result = CSharpType.DateTimeOffset;
                    break;                    
                case "timestamp without time zone":
                    result = CSharpType.DateTime;
                    break;
                case "date":
                    result = CSharpType.DateOnly;
                    break;
                case "interval":
                    result = CSharpType.TimeSpan;
                    break;
                case "time without time zone":
                    result = CSharpType.TimeSpan;
                    break;
                // Бинарные и специфичные
                case "uuid":
                    result = CSharpType.Guid;
                    break;
                case "bytea":
                    result = CSharpType.ByteArray;
                    break;
            }
            return result;
        }

        public static object ParseToCSharpType(CSharpType type, string value)
        {
            if (string.IsNullOrEmpty(value)) return null;

            switch (type)
            {
                case CSharpType.Int:
                    return int.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
                case CSharpType.Long:
                    return long.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
                case CSharpType.Short:
                    return short.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
                case CSharpType.Decimal:
                    return decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
                case CSharpType.Double:
                    return double.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
                case CSharpType.Float:
                    return float.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
                case CSharpType.String:
                    return value;
                case CSharpType.Bool:
                    // Postgres возвращает 't'/'f', 'true'/'false', '1'/'0'
                    if (value == "t" || value == "1" || value.ToLower() == "true") return true;
                    return false;
                case CSharpType.DateTime:
                    return DateTime.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
                case CSharpType.DateTimeOffset:
                    return DateTimeOffset.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
                case CSharpType.DateOnly:
                    // Если .NET 6+ недоступен, используйте DateTime.Date
                    return DateTime.Parse(value, System.Globalization.CultureInfo.InvariantCulture).Date;
                case CSharpType.Guid:
                    return new Guid(value);
                case CSharpType.ByteArray:
                    // Postgres bytea обычно идет в формате hex: \xDEADBEEF
                    if (value.StartsWith("\\x")) value = value.Substring(2);
                    return Enumerable.Range(0, value.Length / 2)
                                     .Select(x => Convert.ToByte(value.Substring(x * 2, 2), 16))
                                     .ToArray();
                case CSharpType.JsonDoc:
                case CSharpType.XmlDoc:
                    return value; // Обычно возвращаются как строки для дальнейшей обработки
                default:
                    return value;
            }
            return null;
        }
        public static string ToSqlLiteral(object value, CSharpType type)
        {
            if (value == null || value == DBNull.Value)
            {
                return "NULL";
            }

            switch (type)
            {
                case CSharpType.String:
                case CSharpType.JsonDoc:
                case CSharpType.XmlDoc:
                    // Экранируем одинарную кавычку, заменяя её на две ''
                    return "'" + value.ToString().Replace("'", "''") + "'";

                case CSharpType.Int:
                case CSharpType.Long:
                case CSharpType.Short:
                    return value.ToString();

                case CSharpType.Decimal:
                case CSharpType.Double:
                case CSharpType.Float:
                    // Обязательно точка как разделитель
                    return Convert.ToDecimal(value).ToString(System.Globalization.CultureInfo.InvariantCulture);

                case CSharpType.Bool:
                    return (bool)value ? "TRUE" : "FALSE";

                case CSharpType.DateTime:
                case CSharpType.DateTimeOffset:
                    // Формат ISO 8601: 'YYYY-MM-DD HH:mm:ss.ffffff'
                    if (value is DateTime dt)
                        return "'" + dt.ToString("yyyy-MM-dd HH:mm:ss.ffffff", System.Globalization.CultureInfo.InvariantCulture) + "'";
                    if (value is DateTimeOffset dto)
                        return "'" + dto.ToString("yyyy-MM-dd HH:mm:ss.ffffff zzz", System.Globalization.CultureInfo.InvariantCulture) + "'";
                    return "'" + value.ToString() + "'";

                case CSharpType.DateOnly:
                    if (value is DateTime date)
                        return "'" + date.ToString("yyyy-MM-dd") + "'";
                    return "'" + value.ToString() + "'";

                case CSharpType.Guid:
                    return "'" + value.ToString() + "'";

                case CSharpType.ByteArray:
                    // Формат Postgres для байтов: E'\\xDEADBEEF' или '\xDEADBEEF'
                    byte[] bytes = (byte[])value;
                    System.Text.StringBuilder hex = new System.Text.StringBuilder(bytes.Length * 2 + 4);
                    hex.Append("DECODE('");
                    foreach (byte b in bytes)
                        hex.Append(b.ToString("X2"));
                    hex.Append("', 'hex')");
                    return hex.ToString();

                case CSharpType.TimeSpan:
                    // Интервал в Postgres: 'HH:mm:ss'
                    TimeSpan ts = (TimeSpan)value;
                    return "'" + ts.ToString(@"hh\:mm\:ss") + "'";

                default:
                    return "'" + value.ToString().Replace("'", "''") + "'";
            }
        }
    }
}

