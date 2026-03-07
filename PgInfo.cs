using Npgsql;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GeoMap
{
    /// <summary>
    /// Базовый класс для упаковки в строку дополнительных данных, 
    /// описывающих представление объекта БД
    /// </summary>
    public class DbCustomExt
    {
        public string Caption { get; set; }
        public string Description { get; set; }
        public string Hint { get; set; }
        public bool Enabled { get; set; }
        public string PictureCode
        {
            get
            {
                string hexString = "";
                using (MemoryStream ms = new MemoryStream())
                {
                    // image — это ваш объект System.Drawing.Image
                    _picture.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    byte[] imageBytes = ms.ToArray();
                    hexString = ToHexString(imageBytes);
                }
                return hexString;
            }
            set
            {
                _picture = EncodePicture(value);
            }
        }
        internal Image Picture => _picture;
        internal string AsXml
        {
            get
            {
                StringWriter fs = new StringWriter();
                _formatter.Serialize(fs, this);
                return fs.ToString();
            }
            set
            {
                using (StringReader reader = new StringReader(value))                
                {
                    try
                    {
                        DbCustomExt source = (DbCustomExt)_formatter.Deserialize(reader);
                        source.CopyTo(this);
                    }
                    catch (Exception e)
                    {
                        string msg = String.Format("Ошибка десериализации объекта \"{0}\": {1}{2}",
                            this.GetType().Name, Environment.NewLine, e.Message);
                        throw new Exception(msg);
                    }
                }
            }
        }
        internal static Image EncodePicture(string pictureCode)
        {
            int length = pictureCode.Length;
            byte[] bytes = new byte[length / 2];
            for (int i = 0; i < length; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(pictureCode.Substring(i, 2), 16);
            }

            using (MemoryStream ms = new MemoryStream(bytes))
            {
                return new Bitmap(ms);
            }
        }
        protected void CopyTo(DbCustomExt target)
        {
            target.Caption = this.Caption;
            target.Description = this.Description;
            target.Hint = this.Hint;
            target.PictureCode = this.PictureCode;
        }
        private static string ToHexString(byte[] bytes)
        {
            char[] c = new char[bytes.Length * 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                byte b = bytes[i];
                int b1 = b >> 4;   // Старший
                int b0 = b & 0xF;  // Младший
                c[i * 2] = (b1.ToString("X"))[0];
                c[i * 2 + 1] = (b0.ToString("X"))[0];
            }
            return new string(c);
        }
        private Image _picture;
        private static XmlSerializer _formatter = new XmlSerializer(typeof(DbCustomExt));
    }

    internal class MetaDataRecord
    {
        internal MetaDataRecord()
        {
            _info = new DbCustomExt();
        }
        internal int Oid;
        internal string Name;
        internal string Comment
        {
            get { return _info.AsXml; }
            set { _info.AsXml = value; }
        }
        internal DbCustomExt Info => _info;
        internal void Clear()
        {
            Oid = 0;
            Name = "";
            Comment = "";
        }
        internal void ReadFromDB(NpgsqlDataReader reader)
        {
            Clear();
            Oid = reader.GetInt32(0);                                                                           
            Name = reader.GetString(1);                                                         
            Comment = reader.GetString(2);                     
        }
        private DbCustomExt _info;
    }
    internal class DbDataBaseInfo
    {
        public DbDataBaseInfo(DbDataBase owner)
        {
            _owner = owner;
            _metaData = new MetaDataRecord();            
            _query = new DbSimpleQuery(owner);
            _query.OnRead = ReadHandler;            
        }        
        public void Read()
        {
            using (NpgsqlCommand cmd = new NpgsqlCommand(_sql, _owner.PgConn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())                
                    _query.Read(reader);
        }
        private void ReadHandler(DbSimpleQuery query, NpgsqlDataReader reader)
        {
            _metaData.ReadFromDB(reader);
        }
        private MetaDataRecord _metaData;
        private DbSimpleQuery _query;
        private static string _sql =
            @"SELECT " +
            @"   oid,   " +
            @"   datname AS name,    " +
            @"   shobj_description(oid, 'pg_database') AS comment " +
            @"FROM pg_database " +
            //@"WHERE datistemplate = false";
            @"WHERE datname = current_database()";
    }
    public class DbSchemasInfo
    {
        private static string _sqlTemplate =
            @"SELECT " + Environment.NewLine +
            @"    oid," + Environment.NewLine +
            @"    nspname AS name, " + Environment.NewLine +
            @"    obj_description(oid, 'pg_namespace') AS comment" + Environment.NewLine +
            @"FROM pg_namespace";
    }
    public class DbTablesInfo
    {
        private static string _sqlTemplate =
            @"SELECT" + Environment.NewLine +
            @"   tbl.oid," + Environment.NewLine +
            @"   tbl.relname AS name," + Environment.NewLine +
            @"   obj_description(tbl.oid, 'pg_class') AS comment" + Environment.NewLine +
            @"FROM pg_namespace skh " + Environment.NewLine +
            @"INNER JOIN pg_class tbl ON tbl.relnamespace = skh.oid" + Environment.NewLine +
            @"WHERE tbl.relkind IN('r', 'v', 'p')" + Environment.NewLine +
            @"    AND skh.nspname = '{0}'";
    }
    public class DbFieldsInfo
    {
    }
    //public class DbRelationsInfo
    //{
    //}
    internal class DbTableInfo_0 : DbTable
    {
        public DbTableInfo_0(DbDataBase ownerConnection) : base(ownerConnection, schema, table)
        {
            InitializeCollumnList();
        }
        public void UpdateFieldsInfo(string targetSection, string targetTableName, ref List<DbFieldInfo_0> fieldsInfo)
        {
            if (fieldsInfo == null)
                fieldsInfo = new List<DbFieldInfo_0>();
            fieldsInfo.Clear();
            string sql = TableInfoQuery(targetSection, targetTableName);
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, OwnerConnection.PgConn))
            {
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DbFieldInfo_0 fi = new DbFieldInfo_0();
                        fi.ReadFromDB(reader);
                        fieldsInfo.Add(fi);
                    }
                }
            }
        }
        private string TableInfoQuery(string targetSection, string targetTableName)
        {
            this.SqlConditions =
                String.Format("table_name = \'{0}\' AND table_schema = \'{1}\'",
                targetTableName, targetSection);
            return this.SelectQuery;
        }
        private void InitializeCollumnList()
        {
            ClearLists();
            AddField("ordinal_position", CSharpType.Int);
            AddField("column_name", CSharpType.String);
            AddField("data_type", CSharpType.String);
            AddField("is_nullable", CSharpType.String);
            AddField("is_generated", CSharpType.String);
            AddField("column_default", CSharpType.String);

            AddOrder("ordinal_position", DbDirection.Ascend);
        }
        private static string schema = "information_schema";
        private static string table = "columns";
    }
    internal class DbFieldInfo_0
    {
        public int Position { get; set; }
        public string Name { get; set; }
        public CSharpType Type { get; set; }
        public bool IsNullable { get; set; }
        public bool IsGenerated { get; set; }
        public bool IsCalcDefault { get; set; }
        public object Default { get; set; }
        public void ReadFromDB(NpgsqlDataReader reader)
        {
            Position = reader.GetInt32(0);                                                      //ordinal_position                      
            Name = reader.GetString(1);                                                         //column_name
            Type = PgTypeMaper.PostgresToCSharp(reader.GetString(2));                           //data_type
            IsNullable = reader.GetString(3).Equals("YES", StringComparison.OrdinalIgnoreCase); //is_nullable
            string generatedStr = reader.IsDBNull(4) ? null : reader.GetString(4);              //is_generated
            IsGenerated = generatedStr == null || generatedStr == "NEVER";
            string defaultStr = reader.IsDBNull(5) ? null : reader.GetString(5);                //column_default        

            IsCalcDefault = IsDefaultFunc(defaultStr, Type);
            if (!string.IsNullOrEmpty(defaultStr) && !IsCalcDefault)
            {
                // Убираем приведение типа 'value'::type -> value
                string cleanDefault = defaultStr;
                if (cleanDefault.Contains("::"))
                {
                    cleanDefault = cleanDefault.Split(':')[0].Trim('\'');
                }

                try { Default = PgTypeMaper.ParseToCSharpType(Type, cleanDefault); }
                catch { Default = null; }
            }
        }
        private bool IsDefaultFunc(string defaultStr, CSharpType type)
        {
            if (string.IsNullOrEmpty(defaultStr)) return false;

            string val = defaultStr.ToLower();

            // 1. Проверяем наличие вызовов функций (наличие скобок, которые не являются частью приведения типа)
            // Функции в Postgres обычно: func_name(...)
            if (val.Contains("(") && val.Contains(")"))
            {
                return true;
            }

            // 2. Проверяем специфичные для Postgres ключевые слова, которые не являются константами
            if (val.Contains("nextval") || val.Contains("current_timestamp") || val.Contains("localtime"))
            {
                return true;
            }

            return false;
        }
    }

}
