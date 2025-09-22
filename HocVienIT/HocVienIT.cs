using BaitapUpDownCasting.HocVien;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapUpDownCasting.HocVienIT
{
    public class HocVienIT : BaitapUpDownCasting.HocVien.HocVien
    {
        public string NgonNguLapTrinh { get; set; }
        public override void AddInfo()
        {
            Console.Write("Nhap ho ten: ");
            HoTen = Console.ReadLine();
            Console.Write("Nhap tuoi: ");
            Tuoi = int.Parse(Console.ReadLine());
            Console.Write("Nhap ngon ngu lap trinh: ");
            NgonNguLapTrinh = Console.ReadLine();
        }
       
        public override void ShowInfo()
        {
            Console.WriteLine("Ho ten: " + HoTen);
            Console.WriteLine("Tuoi: " + Tuoi);
            Console.WriteLine("Ngon ngu lap trinh: " + NgonNguLapTrinh);
        }
    }
}
