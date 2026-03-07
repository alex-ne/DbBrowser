using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GeoMap
{
    public enum CellDesignStyle
    {
        Enabled,
        Disabled,
        Selected,
        Focused
    }
    public static class DefaultTextDesign
    {
        public static SortedList<CellDesignStyle, TextDesign> Design => _design;
        private static SortedList<CellDesignStyle, TextDesign> _design = new SortedList<CellDesignStyle, TextDesign>();
    }   
    public class TextDesign
    {
        public TextDesign()
        {
        }
        public Font Font { get; set; }
        public Color FontColor { get; set; }
        public Color GroundColor { get; set; }
        public void CopyTo(TextDesign target)
        {
            target.Font = new Font(this.Font, this.Font.Style);
            target.FontColor = Color.FromArgb(this.FontColor.A, this.FontColor.R, this.FontColor.G, this.FontColor.B);
            target.GroundColor = Color.FromArgb(this.GroundColor.A, this.GroundColor.R, this.GroundColor.G, this.GroundColor.B);
        }
        public void SetDefaultDesign(CellDesignStyle style)
        {
            DefaultTextDesign.Design[style].CopyTo(this);
        }
    }
    public class PictureDesign
    {
        public ContentAlignment PictureAlign { get; set; }
        public SortedList<Guid, string> PictireCode { get; set; }
        internal Image this[Guid index]
        {
            get
            {
                if (!PictireCode.ContainsKey(index)) return null;
                string code = PictireCode[index];
                return (Image)DbCustomExt.EncadePicture(code);
            }
        }
        internal Image ConvertToStyle(Image source, CellDesignStyle style)
        {
            return source;
        }
    }
    public class CommonDesign
    {
        public CommonDesign()
        {
           
        }
        public TextDesign this[CellDesignStyle style]
        {
            get { return _baseTextDesign[style];  }
            set { _baseTextDesign[style] = value; }
        }   
        public Margins CellMargins { get; set; }
        public ContentAlignment TextAlign { get; set; }
        public int ColumnWidth { get; set; }
        public PictureDesign Pictures { get; set; }
        [XmlIgnore]
        public Func<CellDesignStyle, object, TextDesign> OnCellDesign { get; set; }
        public TextDesign CellTextDesign(CellDesignStyle style, object value)
        {
            return OnCellDesign is null
                ? this[style]
                : OnCellDesign(style, value);
        }
        private SortedList<CellDesignStyle, TextDesign> _baseTextDesign = new SortedList<CellDesignStyle, TextDesign>();
    }
    public class ColumnDesign_1
    {
        public DbField OwnerColumn { get; }
        public string Caption { get; set; }
        public string Description { get; set; }
        public bool Visible { get; set; }
        public int ColumnWidth { get; set; }
        public Func<DbField, object, string> OnConvertToText { get; set; }
        public Func<DbField, object, string> OnDescriptValue { get; set; }
        public string GetValueText(object value)
        {
            return OnConvertToText is null
                ? value.ToString()
                : OnConvertToText(this.OwnerColumn, value);
        }
        public string GetValueDescriotion(object value)
        {
            return OnDescriptValue is null
                ? value.ToString()
                : OnDescriptValue(this.OwnerColumn, value);
        }
        public class GridDesign
        {
            public string Caption { get; set; }
            public string Description { get; set; }
            public TextDesign GridTextDesign { get; set; }
        }
    }


}
