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
    //public class DbCustomExt
    //{
    //    public string Caption { get; set; }
    //    public string Description { get; set; }
    //    public string Hint { get; set; }
    //    public bool Enabled { get; set; }
    //    public string PictureCode
    //    {
    //        get
    //        {
    //            string hexString = "";
    //            using (MemoryStream ms = new MemoryStream())
    //            {
    //                // image — это ваш объект System.Drawing.Image
    //                _picture.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
    //                byte[] imageBytes = ms.ToArray();
    //                hexString = ToHexString(imageBytes);
    //            }
    //            return hexString;
    //        }
    //        set
    //        {
    //            _picture = EncadePicture(value);                
    //        }
    //    }
    //    internal Image Picture => _picture;
    //    internal string AsXml
    //    {
    //        get
    //        {
    //            StringWriter fs = new StringWriter();
    //            _formatter.Serialize(fs, this);                
    //            return fs.ToString();
    //        }
    //        set
    //        {
    //            using (StringReader reader = new StringReader(value))
    //            {
    //                DbCustomExt source = (DbCustomExt)_formatter.Deserialize(reader);
    //                source.CopyTo(this);
    //            }
    //        }
    //    }
    //    internal static Bitmap EncadePicture(string pictureCode)
    //    {
    //        int length = pictureCode.Length;
    //        byte[] bytes = new byte[length / 2];
    //        for (int i = 0; i < length; i += 2)
    //        {
    //            bytes[i / 2] = Convert.ToByte(pictureCode.Substring(i, 2), 16);
    //        }

    //        using (MemoryStream ms = new MemoryStream(bytes))
    //        {
    //            return new Bitmap(ms);
    //        }
    //    }
    //    protected void CopyTo(DbCustomExt target)
    //    {
    //        target.Caption = this.Caption;
    //        target.Description = this.Description;
    //        target.Hint = this.Hint;
    //        target.PictureCode = this.PictureCode;
    //    }
    //    private static string ToHexString(byte[] bytes)
    //    {
    //        char[] c = new char[bytes.Length * 2];
    //        for (int i = 0; i < bytes.Length; i++)
    //        {
    //            byte b = bytes[i];
    //            int b1 = b >> 4;   // Старший
    //            int b0 = b & 0xF;  // Младший
    //            c[i * 2] = (b1.ToString("X"))[0];
    //            c[i * 2 + 1] = (b0.ToString("X"))[0];
    //        }
    //        return new string(c);
    //    }
    //    private Bitmap _picture;
    //    private static XmlSerializer _formatter = new XmlSerializer(typeof(DbCustomExt));
    //}
    /// <summary>
    /// Дополнительные данные БД
    /// </summary>
    public class DbDataBaseExt : DbCustomExt
    {
        public string MetaName { get; set; }
        protected void CopyTo(DbCustomExt target)
        {
            DbDataBaseExt trg = (DbDataBaseExt)target;
            base.CopyTo(trg);
            trg.MetaName = this.MetaName;
        }
    }
    /// <summary>
    /// Дополнительные данные схемы
    /// </summary>
    public class DbSchemaExt : DbCustomExt
    {
        [XmlIgnore]
        public string Hint { get; set; }
        [XmlIgnore]
        public string PictureCode { get; set; } 
    }
    /// <summary>
    /// Дополнительные данные схемы
    /// </summary>
    public class DbTableExt : DbCustomExt
    {

    }

    //public enum DbLinkAction
    //{
    //    none,
    //    not,
    //    and,
    //    or,
    //    xor,
    //    negativ,
    //    add,
    //    diff,
    //    mult,
    //    div,
    //    more,
    //    lowe,
    //    moreequal,
    //    loweequal,
    //    equal,
    //    concat,
    //    contain
    //}
    //public class SqlCondition
    //{
    //    public DbLinkAction Action { get; set; }
    //    public SqlCondition Left { get; set; }
    //    public SqlCondition Right { get; set; }
    //    public object LeftValue { get; set; }
    //    public object RightValue { get; set; }

    //}
}
