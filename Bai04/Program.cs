using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    class PhanSo : IComparable<PhanSo>
    {
        public int Tu { get; set; }
        public int Mau { get; set; }

        public PhanSo(int tu = 0, int mau = 1)
        {
            if (mau == 0)
                throw new DivideByZeroException("Mẫu số không được bằng 0");
            Tu = tu;
            Mau = mau;
            RutGon();
        }

        private void RutGon()
        {
            int gcd = UCLN(Math.Abs(Tu), Math.Abs(Mau));
            Tu /= gcd;
            Mau /= gcd;
            if (Mau < 0)
            {
                Tu = -Tu;
                Mau = -Mau;
            }
        }

        private int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int r = a % b;
                a = b;
                b = r;
            }
            return a;
        }

        public static PhanSo operator +(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Mau + b.Tu * a.Mau, a.Mau * b.Mau);
        }

        public static PhanSo operator -(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Mau - b.Tu * a.Mau, a.Mau * b.Mau);
        }

        public static PhanSo operator *(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Tu, a.Mau * b.Mau);
        }

        public static PhanSo operator /(PhanSo a, PhanSo b)
        {
            if (b.Tu == 0)
                throw new DivideByZeroException("Không thể chia cho phân số có tử số = 0");
            return new PhanSo(a.Tu * b.Mau, a.Mau * b.Tu);
        }

        public double GiaTri()
        {
            return (double)Tu / Mau;
        }

        public int CompareTo(PhanSo other)
        {
            double gt1 = this.GiaTri();
            double gt2 = other.GiaTri();
            if (gt1 > gt2) return 1;
            if (gt1 < gt2) return -1;
            return 0;
        }

        public override string ToString()
        {
            return $"{Tu}/{Mau}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Tính toán hai phân số ===");
            Console.Write("Nhập tử số 1: ");
            int tu1 = int.Parse(Console.ReadLine());
            Console.Write("Nhập mẫu số 1: ");
            int mau1 = int.Parse(Console.ReadLine());
            Console.Write("Nhập tử số 2: ");
            int tu2 = int.Parse(Console.ReadLine());
            Console.Write("Nhập mẫu số 2: ");
            int mau2 = int.Parse(Console.ReadLine());

            PhanSo a = new PhanSo(tu1, mau1);
            PhanSo b = new PhanSo(tu2, mau2);

            Console.WriteLine($"\nPhân số thứ nhất: {a}");
            Console.WriteLine($"Phân số thứ hai: {b}");
            Console.WriteLine($"Tổng: {a + b}");
            Console.WriteLine($"Hiệu: {a - b}");
            Console.WriteLine($"Tích: {a * b}");
            Console.WriteLine($"Thương: {a / b}");

            Console.WriteLine("\n=== Làm việc với dãy phân số ===");
            Console.Write("Nhập số lượng phân số: ");
            int n = int.Parse(Console.ReadLine());

            List<PhanSo> ds = new List<PhanSo>();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nPhân số thứ {i + 1}:");
                Console.Write("  Tử số: ");
                int tu = int.Parse(Console.ReadLine());
                Console.Write("  Mẫu số: ");
                int mau = int.Parse(Console.ReadLine());
                ds.Add(new PhanSo(tu, mau));
            }

            PhanSo max = ds[0];
            foreach (PhanSo p in ds)
                if (p.GiaTri() > max.GiaTri())
                    max = p;

            ds.Sort();

            Console.WriteLine($"\nPhân số lớn nhất: {max}");
            Console.WriteLine("Danh sách phân số sau khi sắp xếp tăng dần:");
            foreach (PhanSo p in ds)
                Console.Write(p + "  ");
            Console.WriteLine();
        }
    }
}
