using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapUpDownCasting.HocVienKinhTe
{
    public class HocVienKinhTe : BaitapUpDownCasting.HocVien.HocVien
    {
        public string ChuyenNganh { get; set; }
        public override void AddInfo()
        {
            Console.Write("Nhap ho ten: ");
            HoTen = Console.ReadLine();
            Console.Write("Nhap tuoi: ");
            Tuoi = int.Parse(Console.ReadLine());
            Console.Write("Nhap chuyen nghanh kinh te: ");
            ChuyenNganh = Console.ReadLine();
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Ho ten: " + HoTen);
            Console.WriteLine("Tuoi: " + Tuoi);
            Console.WriteLine("Chuyen nghanh kinh te: " + ChuyenNganh);
        }
    }
}
