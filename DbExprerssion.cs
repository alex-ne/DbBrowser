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
    public class DbCustomInfo
    {
        public string Caption { get; set; }
        public string Description { get; set; }
        public string Hint { get; set; }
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
                int length = value.Length;
                byte[] bytes = new byte[length / 2];
                for (int i = 0; i < length; i += 2)
                {
                    bytes[i / 2] = Convert.ToByte(value.Substring(i, 2), 16);
                }

                // 2. Создаем изображение из массива байтов
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    _picture = new Bitmap(ms);
                }
            }
        }
        internal Image Picture => _picture;
        public void CopyTo(DbCustomInfo target)
        {
            target.Caption = this.Caption;
            target.Description = this.Description;
            target.Hint = this.Hint;
            target.PictureCode = this.PictureCode;
        }
        public static string ToHexString(byte[] bytes)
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
                    DbCustomInfo source = (DbCustomInfo)_formatter.Deserialize(reader);
                    source.CopyTo(this);
                }
            }
        }
        private Bitmap _picture;
        private static XmlSerializer _formatter = new XmlSerializer(typeof(DbCustomInfo));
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
