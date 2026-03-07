using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;


namespace GeoMap
{
    public delegate T SqlObjReader<T>(string sqlTemplate, int id);
    public delegate List<T> SqlListReader<T>(string sql);

    public enum DbActionType
    {
        Select,
        Insert,
        Delete,
        Update
    }


    public class DbDataBase
    {        
        public DbDataBase(string metaName)
        {
            MetaName = metaName;
            Id = GetDBObjectID(MetaName);
            IsLoaded = false;
            Server = "localhost";
            Port = 5432;
            TimeOut = 10000;
            Login = "postgres";
        }
        public Guid Id { get; }
        public string Server { get; set; }
        public int Port { get; set; }
        public int TimeOut { get; set; }
        public string Login { get; private set; }
        public string Name { get; set; }
        /// <summary>
        /// Имя, уникальное для метаданных или назначения базы.
        /// Объекты DbDataBase внутри разных баз с одинаковом MetaName
        /// могут отождествляться по Id
        /// </summary>
        public string MetaName { get; }
        public int SchemaCount => _schemaList.Count;
        public DbSchema this[int index]
        {
            get { return index <= 0 && index < SchemaCount ? _schemaList[index] : null; }
        }
        public DbSchema SchemaByName(string schemaName)
        {
            return _schemaList.Find(schema => schema.Name.ToLower() == schemaName.ToLower().Trim());
        }

        public bool Connect(string login, string password)
        {
            bool result = false;
            try
            {
                Login = login; 
                PgConn.ConnectionString = GetConnectedString(login, password);
                PgConn.Open();
            }
            finally
            {
                result = PgConn.State == ConnectionState.Open;
            }
            return result;
        }
        public bool Disonnect()
        {
            bool result = false;
            if (PgConn.State != ConnectionState.Closed)
            {
                try
                {
                    PgConn.Close();
                }
                finally
                {
                    result = PgConn.State == ConnectionState.Closed;
                }
            }
            return result;
        }
        public bool Connected { get { return PgConn.State == ConnectionState.Open; } }
        public bool IsLoaded { get; set; }
        /// <summary>
        /// Коннекция PostgreSql
        /// </summary>
        internal NpgsqlConnection PgConn = new NpgsqlConnection();
        public static Guid GetDBObjectID(string fullName)
        {
            if (string.IsNullOrEmpty(fullName))
                return Guid.Empty;

            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(fullName);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return new Guid(hashBytes);
            }
        }
        private string GetConnectedString(string login, string password)
        {
            return String.Format(_connectingStringTemplate,
                Server, Port, TimeOut, Name, login, password);
        } 
        private static string _connectingStringTemplate =
            "Server={0};Port={1};CommandTimeout={2};Database={3};User ID={4};Password={5}";
        private List<DbSchema> _schemaList = new List<DbSchema>();
    }
    //public class DbConnect
    //{
    //    private static string _connectingStringTemplate =
    //        "Server=localhost;Port=5432;CommandTimeout=10000;Database={0};User ID=postgres;Password={1}";
    //    private string _dataBase = "kalamkas_sps";
    //    private string _password;
    //    internal NpgsqlConnection PgConn = new NpgsqlConnection();
    //    public DbConnect()
    //    {
    //        IsLoaded = false;
    //    }
    //    public bool Connect(string dataBase, string password)
    //    {
    //        _dataBase = dataBase;
    //        _password = password;
    //        bool result = false;
    //        try
    //        {
    //            PgConn.ConnectionString = String.Format(_connectingStringTemplate, _dataBase, _password);
    //            PgConn.Open();
    //        }
    //        finally
    //        {
    //            result = PgConn.State == ConnectionState.Open;
    //        }
    //        return result;
    //    }
    //    public bool Disonnect()
    //    {
    //        bool result = false;
    //        if (PgConn.State != ConnectionState.Closed)
    //        {
    //            try
    //            {
    //                PgConn.Close();
    //            }
    //            finally
    //            {
    //                result = PgConn.State == ConnectionState.Closed;
    //            }
    //        }
    //        return result;
    //    }
    //    public bool Connected { get { return PgConn.State == ConnectionState.Open; } }
    //    public bool IsLoaded { get; set; }
    //    public static Guid GetDBObjectID(string fullName)
    //    {
    //        if (string.IsNullOrEmpty(fullName))
    //            return Guid.Empty;

    //        using (MD5 md5 = MD5.Create())
    //        {
    //            byte[] inputBytes = Encoding.UTF8.GetBytes(fullName);
    //            byte[] hashBytes = md5.ComputeHash(inputBytes);
    //            return new Guid(hashBytes);
    //        }
    //    }
    //}

    public enum DbDirection
    {
        Ascend,
        Descend
    }
    public class DbSchema : List<DbTable>
    {
        public DbSchema(DbDataBase ownerDataBase, string schema) : base()
        {
            OwnerDataBase = ownerDataBase;
            Name = schema;
            Id = DbDataBase.GetDBObjectID(FullName);
        }
        public DbDataBase OwnerDataBase { get; }
        public Guid Id { get; }
        public string Name { get; }
        public bool Enabled { get; set; }
        public int TableCount => _tableList.Count;
        public DbTable this[int index]
        {
            get { return index <= 0 && index < TableCount ? _tableList[index] : null; }
        }
        public DbTable TableByName(string tableName)
        {
            return _tableList.Find(table => table.Name.ToLower() == tableName.ToLower().Trim());
        }
        internal string FullName => OwnerDataBase.MetaName + "." + Name;
        private List<DbTable> _tableList = new List<DbTable>();
    }
    public class DbSimpleQuery
    {
        public DbSimpleQuery(DbDataBase ownerDataBase) : base()
        {
            OwnerDataBase = ownerDataBase;
            Fields = new List<DbField>();
        }
        public DbDataBase OwnerDataBase { get; }
        public Guid Id => DbDataBase.GetDBObjectID(OwnerDataBase.MetaName + "; Query:" + Environment.NewLine + Sql);
        public string Sql { get; set; }
        public int FieldCount => Fields.Count;
        public List<DbField> Fields { get; }
        public Action<DbSimpleQuery, NpgsqlDataReader> OnRead { get; set; }
        public SortedList<DbField, object> Read(NpgsqlDataReader reader)
        {
            OnRead?.Invoke(this, reader);           

            SortedList<DbField, object> result = new SortedList<DbField, object>();
            for (int k = 0; k < FieldCount; k++)            
                result.Add(Fields[k], Fields[k].Read(reader));

            return result;
        }
    }
    public class DbTable
    {
        public DbTable(DbSchema ownerSchema, string table)
        {
            OwnerSchema = ownerSchema;
            Name = table;
            Initialize();
            OrderList = new SortedList<int, DbDirection>();
            Id = DbDataBase.GetDBObjectID(FullName);
        }
        public DbSchema OwnerSchema { get; }
        public Guid Id { get; }
        public string Name { get; }
        public DbField PrimaryKey { get; private set; }
        public int FieldCount => _fieldList.Count;
        public DbField this[int index]
        {
            get { return index <= 0 && index < FieldCount ? _fieldList[index] : null; }
        }
        public DbField FieldByName(string fieldName)
        {
            return _fieldList.Find(field => field.Name.ToLower() == fieldName.ToLower().Trim());
        }
        public int IndexFeldByName(string fieldName)
        {
            return _fieldList.FindIndex(field => field.Name.ToLower() == fieldName.ToLower().Trim());
        }
        /// <summary>
        /// Общее кол-во строк, которые должен вернуть запрос без ограничений
        /// </summary>
        public int RecordCount { get; }
        /// <summary>
        /// Количестко строк, запрашиваемых для считывания
        /// </summary>
        public int CashRecordCount { get; set; }
        public SortedList<Guid, DbRecord> RecordList => _recordList;
        public List<Guid> Filter { get; }
        public bool Filtered { get; set; }
        public bool Refresh(int maxRecordCount = -1, bool filtered = false)
        {

            return false;
        }
        public bool Insert(DbRecord records)
        {
            return false;
        }
        public bool Insert(List<DbRecord> records)
        {
            return false;
        }
        public bool Update(List<DbRecord> records)
        {
            return false;
        }
        public bool Update(List<Guid> recordIDs)
        {
            return false;
        }
        public bool Delete(bool filtered = false)
        {
            return false;
        }
        public Action<DbTable, Guid[], Exception> OnError { get; set; }
        public Action<DbRecord, Exception> OnRecordError { get; set; }
        /// <summary>
        /// Содержимое секции WHERE в sql-запросе
        /// </summary>
        public string SqlConditions { get; set; }
        /// <summary>
        /// Список пар (индекс столбца - направление) для формирования секции ORDER запрса
        /// </summary>
        public SortedList<int, DbDirection> OrderList { get; set; }
        public string SelectQuery
        {
            get {  return GetSelectQuery(); }
        }
        public void ReadRecordList<T>(List<T> target, int maxRecordCount = -1, string whereSection = "", string orderSection = "")
        {
            //...
        }
        public T ReadRecordObject<T>(int id)
        {
            return default(T);
        }
        internal string FullName => OwnerSchema.FullName + "." + Name;
        internal int GetFieldIndex(DbField field)
        {
            return _fieldList.IndexOf(field);
        }
        protected string GetSelectQuery()
        {
            string result = "SELECT " + Environment.NewLine + 
                GetFieldList(false) + GetRowLimiter() + Environment.NewLine +
                "FROM " + GetFromSection();
            string where = GetWhereSection();
            string order = GetOrderSection();
            result += where != "" ? Environment.NewLine + where : "";
            result += order != "" ? Environment.NewLine + order : "";
            return result;
        }
        private string GetFieldList(bool forInsert)
        {
            string fieldLine = "";
            for (int k = 0; k < FieldCount; k++)
            {
                DbField field = this[k];
                if (field is null) continue;
                if (forInsert && field.IsReadOnly) continue;

                fieldLine += fieldLine != "" ? ", " + Environment.NewLine : "";
                fieldLine += field.Name;
            }
            return fieldLine;
        }

        protected string GetRowLimiter()
        {
            //Вариант MS SQL : return CashRecordCount > 0 ? "Top " + CashRecordCount.ToString() : ""; 
            return CashRecordCount > 0 ? Environment.NewLine + "LIMIT " + CashRecordCount.ToString() : "";
        }

        protected string GetFromSection()
        {
            string result = "";
            result += Section != "" ? Section + "." : "";
            result += Name;
            return result;
        }
        protected string GetWhereSection()
        {
            string result = SqlConditions != "" ? "WHERE " + SqlConditions : "";
            return result;
        }
        protected string GetOrderSection()
        {
            string result = "";
            for (int k = 0; k < FieldCount; k++)
            {
                int idx = OrderList.Keys[k];
                DbDirection dir = OrderList.Values[k];
                result += result != "" ? ", " : "";
                result += this[idx].Name +
                    (dir == DbDirection.Descend ? " desc" : "");
            }
            result = result != "" ? "ORDER BY " + result : "";
            return result;
        }

        protected void AddOrder(string name, DbDirection dir)
        {
            int index = IndexFeldByName(name);
            if (index > -1)
                this.OrderList.Add(index, dir);
        }
        protected void AddField(string name, CSharpType type)
        {
            DbField field = new DbField((DbTable)this);
            field.InitializeField(name, type);
            this._fieldList.Add(field);
        }
        protected void ClearLists()
        {
            this._fieldList.Clear();
            this.OrderList.Clear();
        }        
        private void Initialize()
        {
            _id = DbConnect.GetDBObjectID(FullName);
            _fieldList.Clear();
            PrimaryKey = null;
            DbTableInfo tableInfo = new DbTableInfo(OwnerConnection);
            tableInfo.UpdateFieldsInfo(Section, Name, ref _fieldsInfo);
            int idx = 0;
            foreach (DbFieldInfo info in _fieldsInfo.OrderBy(info => info.Position))
            {
                DbField field = new DbField(this);
                field.InitializeField(info);
            }
            DbRelationsInfo relInfo = new DbRelationsInfo(OwnerConnection);
            relInfo.UpdateRelationsInfo(Section, Name, ref _relations);
            foreach (DbFieldRelation relation in _relations)
            {
                if (relation.ConstraintType == "PRIMARY KEY")
                {
                    string nm = relation.ColumnName;
                    DbField field = FieldByName(nm);
                    if (field != null)
                    {
                        PrimaryKey = field;
                        break;
                    }
                }
            }
        }

        private Guid _id;
        private List<DbField> _fieldList = new List<DbField>();
        private SortedList<Guid, DbRecord> _recordList = new SortedList<Guid, DbRecord>();

        private List<DbFieldInfo> _fieldsInfo;
        private List<DbFieldRelation> _relations;
    }
    public class DbField
    {
        public DbField(DbTable owner)
        {
            this.OwnerTable = owner;
        }
        public DbTable OwnerTable { get; }
        public int Index => OwnerTable.GetFieldIndex(this);
        public string Name { get; private set; }
        public CSharpType Type { get; private set; }
        public bool IsNullable { get; private set; }
        public bool IsReadOnly { get { return IsGenerated || IsCalcDefault; } }
        public bool IsGenerated { get; private set; }
        public bool IsCalcDefault { get; private set; }
        public object Default { get; set; }
        public bool IsPrimaryKey { get { return OwnerTable.PrimaryKey == this; } }
        /// <summary>
        /// Если столбец является внешним клчем - ссылка на первичный ключ соответствующей мастер-таблицы
        /// </summary>
        public DbField ParentKey { get; }
        /// <summary>
        /// Если столбец является первичным клчем - список ссылок на внешние ключи соответствующих детальных таблиц
        /// </summary>
        public List<DbField> ChildKeys { get; }    
        public Func<DbField, object, bool> Constrain { get; set; }
        public Func<DbField, object, (bool, string)> OnValidateValue { get; set; }
        public object Read(NpgsqlDataReader reader)
        {
            return reader[Name];
        }
        public bool IsConstrainSatisfied(object value)
        {
            return !(Constrain is null)
                ? Constrain(this, value)
                : true;
        }
        public (bool, string) ValidateValue(object value)
        {
            return OnValidateValue is null
                ? DefaultValidateValue(value)
                : OnValidateValue(this, value);
        }
        public void InitializeField(string name, CSharpType type,
            bool isNullable = true, bool isGenerated = false, bool isCalcDefault = false,
            object defaultValue = null)
        {
            Name = name;
            Type = type;
            IsNullable = isNullable;
            IsGenerated = isGenerated;
            IsCalcDefault = isCalcDefault;
            Default = defaultValue;
        }
        internal string FullName => OwnerTable.Name + "." + Name;
        internal void InitializeField(DbFieldInfo info)
        {
            Name = info.Name;
            Type = info.Type;
            IsNullable = info.IsNullable;
            IsGenerated = info.IsGenerated;
            IsCalcDefault = info.IsCalcDefault;
            Default = info.Default;
        }
        private (bool, string) DefaultValidateValue(object value)
        {
            bool isValid = true;
            string error = "";
            //.......
            return (isValid, error);
        }

        private List<DbField> _childKeys;
    }
    public class DbRecord
    {
        public DbRecord(DbTable ownerTable)
        {
            OwnerTable = ownerTable;
            _cellValues = new List<DbCell>();
            InitializeCellList();
        }
        public DbTable OwnerTable { get; }
        public Guid Id
        {
            get { return (Guid)_keyCell.Value; }
            private set { _keyCell.Value = value; }
        }
        public bool IsModified
        {
            get
            {
                foreach (DbCell cell in _cellValues)                
                    if (cell.IsModified) return true;                
                return false;
            }
        }
        public int CellCount => _cellValues.Count;
        public DbCell this[int index]
        {
            get { return index >= 0 && index < CellCount ? _cellValues[index] : null; }
        }
        public bool Refresh(Guid id 
            //= Guid.Empty
            )
        {
            if (id == null) return false;
            if (id != Guid.Empty) Id = id;
            if (Id == null || Id == Guid.Empty) return false;

            string
                s = GetFieldList(false),
                f = GetTableName(),
                w = GetRowCondition();

            if (s == "" || f == "" || w == "") return false;

            string sql = String.Format("SELECT {0}" +
                Environment.NewLine + "FROM {1}" +
                Environment.NewLine + "WHERE {2}", s, f, w);

            try
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, OwnerTable.OwnerConnection.PgConn))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        this.ReadFromDB(reader);
                    }
                }
                ApplyChanges();
            }
            catch (Exception e)
            {                
                DoError(e);
                CancelChanges();
                return false;
            }
            return true;
        }
        public bool Update()
        {
            if (Id == null || Id == Guid.Empty) return false;
            string                
                f = GetTableName(),
                v = GetValueList(false),
                w = GetRowCondition();

            if (v == "" || f == "" || w == "") return false;

            string sql = String.Format("UPDATE {0}" +
                Environment.NewLine + "SET {1}" +
                Environment.NewLine + "WHERE {2}", f, v, w);

            try
            { 
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, OwnerTable.OwnerConnection.PgConn))
                {
                    cmd.ExecuteNonQuery();
                }
                ApplyChanges();
            }
            catch (Exception e)
            {
                DoError(e);
                return false;
            }
            return true;
        }
        public bool Insert()
        {
            string
                f = GetTableName(),
                t = GetFieldList(true),
                v = GetValueList(true),
                r = OwnerTable.PrimaryKey.Name;

            if (t == "" || f == "" || v == "") return false;

            string sql = String.Format("INSERT INTO {0} ( {1} )" +
                Environment.NewLine + "VALUES ( {2} )" +
                Environment.NewLine + "RETURNING {3}", f, t, v, r);            

            try
            { 
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, OwnerTable.OwnerConnection.PgConn))
                {                    
                    Id = (Guid)cmd.ExecuteScalar();                    
                }
                ApplyChanges();
            }
            catch (Exception e)
            {
                DoError(e);
                return false;
            }
            return true;
        }
        public bool Delete()
        {            
            if (Id == null || Id == Guid.Empty) return false;
            string
                f = GetTableName(),
                w = GetRowCondition();

            if (f == "" || w == "") return false;

            string sql = String.Format("DELETE FROM {0} WHERE {1}", f, w);

            try
            { 
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, OwnerTable.OwnerConnection.PgConn))
                {
                    cmd.ExecuteNonQuery();
                }
                Id = Guid.Empty;
                ApplyChanges();
            }
            catch (Exception e)
            {
                DoError(e);
                return false;
            }
            return true;
        }       
    
        internal void CancelChanges()
        {
            foreach (var cell in _cellValues)
                cell.CancelChanges();            
        }
        internal void ApplyChanges()
        {
            foreach (var cell in _cellValues)
                cell.ApplyChanges();
        }
        internal void ReadFromDB(NpgsqlDataReader reader)
        {
            foreach (var cell in _cellValues)
            {
                cell.ReadFromDB(reader);
            }              
        }
        private string GetFieldList(bool forInsert)
        {
            string fieldLine = "";
            for (int k = 0; k < CellCount; k++)
            {
                DbField field = this[k].OwnerField;
                if (field is null) continue;
                if (forInsert && field.IsReadOnly) continue;

                fieldLine += fieldLine != "" ? ", " + Environment.NewLine : "";
                fieldLine += field.Name;
            }
            return fieldLine;
        }
        private string GetValueList(bool forInsert)
        {
            string fieldLine = "";
            for (int k = 0; k < CellCount; k++)
            {
                DbCell cell = this[k];
                DbField field = cell.OwnerField;
                if (field is null) continue;
                if (field.IsReadOnly) continue;

                string str = forInsert
                    ? cell.AsString
                    : String.Format(Environment.NewLine + "{0} = {1}", field.Name, cell.AsString);

                fieldLine += fieldLine != "" ? ", " : "";
                fieldLine += str;
            }
            return fieldLine;
        }
        private string GetTableName()
        {
            string result = "";
            result += OwnerTable.Section != "" ? OwnerTable.Section + "." : "";
            result += OwnerTable.Name;
            return result;
        }
        private string GetRowCondition()
        {
            return (Id == null || Id == Guid.Empty) 
                ? "" : String.Format(@"ID = '{0}'", Id);
        }
        private void DoError(Exception e)
        {
            if (OwnerTable.OnError != null)
            {
                Guid[] ids = { Id };
                OwnerTable.OnError(this.OwnerTable, ids, e);
            }
        }

        private void InitializeCellList()
        {
            _cellValues.Clear();
            for (int k = 0; k < OwnerTable.FieldCount; k++)
            {
                DbField field = OwnerTable[k];
                DbCell cell = new DbCell(field, this);
                _cellValues.Add(cell);
                if (field == OwnerTable.PrimaryKey)
                    _keyCell = cell;
            }
            _keyCell.Value = Guid.Empty;
        }
        private List<DbCell> _cellValues;
        private DbCell _keyCell;
    }
    public class DbCell
    {
        public DbCell(DbField ownerField, DbRecord ownerRecord)
        {
            OwnerField = ownerField;
            OwnerRecord = ownerRecord;
        }
        public DbField OwnerField { get; }
        public DbRecord OwnerRecord { get; }
        public CSharpType ValueType { get { return OwnerField.Type; } }
        public object Value
        {
            get { return _value; }
            set
            {
                _prior = _value;
                _value = value;
            }
        }
        public string AsString
        {
            get { return PgTypeMaper.ToSqlLiteral(_value, ValueType); }
            set { _value = PgTypeMaper.ParseToCSharpType(ValueType, value); }
        }
        public bool IsModified { get { return _prior != _value; } }
        internal void CancelChanges()
        {
            _value = _prior;
        }
        internal void ApplyChanges()
        {
            _prior = _value;
        }
        internal void ReadFromDB(NpgsqlDataReader reader)
        {
            if (OwnerField is null) return;
            string cv = reader[OwnerField.Name].ToString();
            _value = PgTypeMaper.ParseToCSharpType(ValueType, cv);
            ApplyChanges();
        }
        private object _value;
        private object _prior;
    }

    //internal class DbFieldInfo
    //{
    //    public int Position { get; set; }
    //    public string Name { get; set; }
    //    public CSharpType Type { get; set; }
    //    public bool IsNullable { get; set; }
    //    public bool IsGenerated { get; set; }
    //    public bool IsCalcDefault { get; set; }
    //    public object Default { get; set; }        
    //    public void ReadFromDB(NpgsqlDataReader reader)
    //    {             
    //        Position = reader.GetInt32(0);                                                      //ordinal_position                      
    //        Name = reader.GetString(1);                                                         //column_name
    //        Type = PgTypeMaper.PostgresToCSharp(reader.GetString(2));                           //data_type
    //        IsNullable = reader.GetString(3).Equals("YES", StringComparison.OrdinalIgnoreCase); //is_nullable
    //        string generatedStr = reader.IsDBNull(4) ? null : reader.GetString(4);              //is_generated
    //        IsGenerated = generatedStr == null || generatedStr == "NEVER";
    //        string defaultStr = reader.IsDBNull(5) ? null : reader.GetString(5);                //column_default        
            
    //        IsCalcDefault = IsDefaultFunc(defaultStr, Type);
    //        if (!string.IsNullOrEmpty(defaultStr) && !IsCalcDefault)
    //        {
    //            // Убираем приведение типа 'value'::type -> value
    //            string cleanDefault = defaultStr;
    //            if (cleanDefault.Contains("::"))
    //            {
    //                cleanDefault = cleanDefault.Split(':')[0].Trim('\'');
    //            }

    //            try { Default = PgTypeMaper.ParseToCSharpType(Type, cleanDefault); }
    //            catch { Default = null; }
    //        }
    //    }
    //    private bool IsDefaultFunc(string defaultStr, CSharpType type)
    //    {
    //        if (string.IsNullOrEmpty(defaultStr)) return false;

    //        string val = defaultStr.ToLower();

    //        // 1. Проверяем наличие вызовов функций (наличие скобок, которые не являются частью приведения типа)
    //        // Функции в Postgres обычно: func_name(...)
    //        if (val.Contains("(") && val.Contains(")"))
    //        {
    //            return true;
    //        }

    //        // 2. Проверяем специфичные для Postgres ключевые слова, которые не являются константами
    //        if (val.Contains("nextval") || val.Contains("current_timestamp") || val.Contains("localtime"))
    //        {
    //            return true;
    //        }

    //        return false;
    //    }
    //}
    internal class DbTableInfo : DbTable
    {
        public DbTableInfo(DbDataBase ownerConnection) : base(ownerConnection, schema, table)
        {
            InitializeCollumnList();
        }
        public void UpdateFieldsInfo(string targetSection, string targetTableName, ref List<DbFieldInfo> fieldsInfo)
        {
            if (fieldsInfo == null)
                fieldsInfo = new List<DbFieldInfo>();
            fieldsInfo.Clear();
            string sql = TableInfoQuery(targetSection, targetTableName);
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, OwnerConnection.PgConn))
            {
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DbFieldInfo fi = new DbFieldInfo();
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
    internal class DbFieldRelation
    {
        public string ColumnName { get; set; }
        public string ConstraintType { get; set; } // PRIMARY KEY / FOREIGN KEY
        public string RefSection { get; set; }
        public string RefTable { get; set; }
        public string RefColumn { get; set; }

        public void ReadFromDB(NpgsqlDataReader reader)
        {
            ColumnName = reader.GetString(0);
            ConstraintType = reader.GetString(1);
            RefSection = reader.IsDBNull(2) ? null : reader.GetString(2);
            RefTable = reader.IsDBNull(3) ? null : reader.GetString(3);
            RefColumn = reader.IsDBNull(4) ? null : reader.GetString(4);
        }
    }
    internal class DbRelationsInfo : DbTable
    {
        public DbRelationsInfo(DbConnect ownerConnection) : base(ownerConnection, "", "")
        {
            InitializeCollumnList();
        }
        public void UpdateRelationsInfo(string targetSection, string targetTableName, ref List<DbFieldRelation> relations)
        {
            if (relations == null)
                relations = new List<DbFieldRelation>();
            relations.Clear();
            string sql = TableInfoQuery(targetSection, targetTableName);
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, OwnerConnection.PgConn))
            {
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DbFieldRelation fr = new DbFieldRelation();
                        fr.ReadFromDB(reader);
                        relations.Add(fr);
                    }
                }
            }
        }      
       
        private string TableInfoQuery(string targetSection, string targetTableName)
        {
            this.SqlConditions =
                String.Format("tc.table_name = \'{0}\' AND tc.table_schema = \'{1}\'",
                targetTableName, targetSection);
            return _query + Environment.NewLine + this.GetWhereSection();
        }
        private void InitializeCollumnList()
        {
            ClearLists();
            AddField("column_name", CSharpType.String);
            AddField("constraint_type", CSharpType.String);
            AddField("foreign_table_schema", CSharpType.String);
            AddField("foreign_table_name", CSharpType.String);
            AddField("foreign_column_name", CSharpType.String);
        }
        private static string _query =
                @"SELECT 
                    kcu.column_name, 
                    tc.constraint_type,
                    ccu.table_schema AS foreign_table_schema,
                    ccu.table_name AS foreign_table_name,
                    ccu.column_name AS foreign_column_name
                FROM information_schema.table_constraints AS tc 
                JOIN information_schema.key_column_usage AS kcu
                  ON tc.constraint_name = kcu.constraint_name
                  AND tc.table_schema = kcu.table_schema
                LEFT JOIN information_schema.constraint_column_usage AS ccu
                  ON ccu.constraint_name = tc.constraint_name
                  AND tc.constraint_type = 'FOREIGN KEY'";
    }

}

// Растройка связей
//public void WireUpRelations(List<DbDataTable> allTables)
//{
//    foreach (var table in allTables)
//    {
//        // 1. Получаем инфо о связях для этой таблицы
//        var relations = relationInfoService.ReadRelationInfo(table.Section, table.Name);

//        foreach (var rel in relations)
//        {
//            var field = table.FieldListList.Find(f => f.Name == rel.ColumnName);
//            if (field == null) continue;

//            if (rel.ConstraintType == "PRIMARY KEY")
//            {
//                // Устанавливаем PK для таблицы
//                // (В вашем классе DbDataTable поле PrimaryKey должно иметь сеттер или метод установки)
//                table.SetPrimaryKey(field);
//            }
//            else if (rel.ConstraintType == "FOREIGN KEY")
//            {
//                // Ищем мастер-таблицу среди загруженных
//                var masterTable = allTables.Find(t => t.Name == rel.RefTable && t.Section == rel.RefSection);
//                if (masterTable != null)
//                {
//                    var masterField = masterTable.FieldListList.Find(f => f.Name == rel.RefColumn);
//                    if (masterField != null)
//                    {
//                        // Устанавливаем ParentKey (ссылка вверх)
//                        field.SetParentKey(masterField);

//                        // Устанавливаем ChildKey (ссылка вниз в мастер-таблицу)
//                        masterField.ChildKeys.Add(field);
//                    }
//                }
//            }
//        }
//    }
//}
