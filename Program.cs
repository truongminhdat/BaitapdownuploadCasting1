using BaitapUpDownCasting.HocVien;
using BaitapUpDownCasting.HocVienIT;
using BaitapUpDownCasting.HocVienKinhTe;

class Program
{
    static void Main(string[] args)
    {
        HocVien[] arr = new HocVien[2];

        for (int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine($"\nNhập học viên thứ {i + 1}");
            Console.Write("Chọn loại học viên (1: IT, 2: Kinh te): ");
            int loai = int.Parse(Console.ReadLine());
            if (loai == 1)
                arr[i] = new HocVienIT();
            else
            {
                arr[i] = new HocVienKinhTe();
            }
            arr[i].AddInfo();
            Console.WriteLine("-------------------------");
        }

        Console.WriteLine("\n=== DANH SÁCH HỌC VIÊN ===");
        foreach (var hv in arr)
        {
            if (hv is HocVienIT)
            {
                Console.WriteLine("Học viên IT:");
            }
            else
            {
                Console.WriteLine("Học viên Kinh tế:");
            }
            hv.ShowInfo();
        }
    }
}