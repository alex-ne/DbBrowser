using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoMap
{
    [Serializable]
    public class WellDayDebet
    {
        public int WellID { get; set; }
        public int PlastID { get; set; }
        public int Y12M { get; set; }
        public double Oil { get; set; }
        public double Water { get; set; }
        public double Gas { get; set; }
        public Action<WellDayDebet> LoadFromDB { get; }
    }

    public class WellDayDebets : SortedList<int, WellDayDebet>
    {
        public Action<WellDayDebets> LoadFromDB { get; }
    }
}
