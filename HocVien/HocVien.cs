using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapUpDownCasting.HocVien
{
    public abstract class HocVien
    {
        public String HoTen { get; set; }
        public int Tuoi { get; set; } = 0;

        public abstract void AddInfo();
        public abstract void ShowInfo();

    }
}
