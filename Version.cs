using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoMap
{
    public class Version : IComparable
    {
        public Version(int[] v)
        {
            _v = new int[v.Count()];
            v.CopyTo(_v, 0);
        }
        public Version(int v1, int v2 = -1, int v3 = -1, int v4 = -1, int v5 = -1)
        {
            int[] v0 = { v1, v2, v3, v4, v5 };
            int n = 1;
            n += v2 >= 0 ? 1 : 0;
            n += v3 >= 0 ? 1 : 0;
            n += v4 >= 0 ? 1 : 0;
            n += v5 >= 0 ? 1 : 0;
            _v = new int[n];
            v0.CopyTo(_v, 0);
        }

        public int PartCount => _v.Count();
        public int this[int index]
        {
            get { return index >= 0 && index < _v.Count() ? _v[index] : -1; }
            set { if (index >= 0 && index < _v.Count()) _v[index] = value; }
        }
        public int CompareTo(object obj)
        {
            Version arg = (Version)obj;
            if (arg is null)
                throw new Exception("Некорректная попытка сравнения версий");
            if (arg.PartCount != PartCount)
                throw new Exception("Попытка сравнения версий несовместимых размерностей");

            int r = 0;
            for (int k = 0; k < PartCount; k++)
            {
                if (this[k] > arg[k])
                {
                    r = 1;
                    break;
                }
                if (this[k] < arg[k])
                {
                    r = -1;
                    break;
                }
            }
            return r;
        }  
        public string AsString
        {
            get
            {           
                return String.Join(".", _v);
            }
            set
            {
                string[] str = value.Split('.');
                int n = str.Length;
                if (n != PartCount)
                    throw new Exception("Попытка присвоить версии значение несовместимой размерности");
                int[] r = new int[n];
                try
                {
                    for (int k = 0; k < n; k++)
                    {
                        r[k] = int.Parse(str[k].Trim());
                    }
                    r.CopyTo(_v, 0);
                }
                catch (Exception e)
                {
                    string message = String.Format("Ошибка чтения версии из строкового значения \"{0}\"", value);
                    throw new Exception(message, e.InnerException);
                }
            }
        }
        private int[] _v; 
    }
}
