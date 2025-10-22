using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap thang (1->12): ");
            int month = int.Parse(Console.ReadLine());
            Console.Write("Nhap nam: ");
            int year = int.Parse(Console.ReadLine());
            Console.WriteLine($"\n       Month: {month:00}/{year}");
            Console.WriteLine("Su  Mo  Tu  We  Th  Fr  Sa");
            DateTime firstDay = new DateTime(year, month, 1);
            int startDay = (int)firstDay.DayOfWeek; // 0 = Sunday, 1 = Monday, ...
            int daysInMonth = DateTime.DaysInMonth(year, month);
            for (int i = 0; i < startDay; i++)
                Console.Write("    ");
            for (int day = 1; day <= daysInMonth; day++)
            {
                Console.Write($"{day,2}  ");
                if ((day + startDay) % 7 == 0)
                    Console.WriteLine();
            }

            Console.WriteLine();
        }
    }
}
