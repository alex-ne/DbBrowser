using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public Font Font { get; set; }
        public Color FontCplor { get; set; }
        public Brush Ground { get; set; }
        public void CopyTo(TextDesign target)
        {
        }
        public static TextDesign GetDefaultDesign(CellDesignStyle style)
        {
            return DefaultTextDesign.Design[style];
        }
    }
    public class CellDesign
    {
        public CellDesign()
        {
           
        }
        public TextDesign this[CellDesignStyle style]
        {
            get { return _baseTextDesign[style];  }
            set { _baseTextDesign[style] = value; }
        }
        public Func<CellDesignStyle, object, TextDesign> OnCellDesign { get; set; }
        public TextDesign CellTextDesign(CellDesignStyle style, object value)
        {
            return OnCellDesign is null
                ? this[style]
                : OnCellDesign(style, value);
        }
        private SortedList<CellDesignStyle, TextDesign> _baseTextDesign = new SortedList<CellDesignStyle, TextDesign>();
    }
    public class ColumnDesign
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
