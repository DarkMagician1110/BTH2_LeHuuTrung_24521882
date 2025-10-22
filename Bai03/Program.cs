using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3
{
    internal class Program
    {
        static bool LaSoNguyenTo(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++)
                if (n % i == 0) return false;
            return true;
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Nhập số dòng: ");
            int m = int.Parse(Console.ReadLine());
            Console.Write("Nhập số cột: ");
            int n = int.Parse(Console.ReadLine());
            int[,] a = new int[m, n];
            Console.WriteLine("Nhập các phần tử của ma trận:");
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"a[{i},{j}] = ");
                    a[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("\nMa trận vừa nhập:");
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write($"{a[i, j]} ");
                Console.WriteLine();
            }
            Console.Write("\nNhập phần tử cần tìm: ");
            int x = int.Parse(Console.ReadLine());
            bool found = false;

            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    if (a[i, j] == x)
                    {
                        Console.WriteLine($"Tìm thấy {x} tại vị trí ({i},{j})");
                        found = true;
                    }
            if (!found)
                Console.WriteLine($"Không tìm thấy phần tử {x} trong ma trận.");

            Console.WriteLine("\nCác phần tử là số nguyên tố trong ma trận:");
            int mark = 0;
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                    if (LaSoNguyenTo(a[i, j]))
                    {
                        Console.Write($"{a[i, j]} ");
                        mark = 1;
                    }
            }
            if (mark == 0)
                Console.WriteLine("Không có phần tử nào là số nguyên tố.");
            Console.WriteLine();
            int dongMax = 0, soLuongMax = 0;
            for (int i = 0; i < m; i++)
            {
                int dem = 0;
                for (int j = 0; j < n; j++)
                    if (LaSoNguyenTo(a[i, j]))
                        dem++;
                if (dem > soLuongMax)
                {
                    soLuongMax = dem;
                    dongMax = i;
                }
            }

            Console.WriteLine($"\nDòng có nhiều số nguyên tố nhất là dòng {dongMax} (có {soLuongMax} số nguyên tố).");
        }
    }
}
