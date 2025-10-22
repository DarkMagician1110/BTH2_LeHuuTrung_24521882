using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Bai2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhap duong dan thu muc: ");
            string path = Console.ReadLine();

            if (!Directory.Exists(path))
            {
                Console.WriteLine("Duong dan khong ton tai!");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Directory of " + path);
            Console.WriteLine();

            string[] dirs = Directory.GetDirectories(path);
            foreach (string dir in dirs)
            {
                DirectoryInfo info = new DirectoryInfo(dir);
                Console.WriteLine(info.LastWriteTime.ToString("dd/MM/yyyy hh:mm tt") + "    <DIR>    " + info.Name);
            }

            string[] files = Directory.GetFiles(path);
            foreach (string file in files)
            {
                FileInfo info = new FileInfo(file);
                Console.WriteLine(info.LastWriteTime.ToString("dd/MM/yyyy hh:mm tt") + "    " + info.Length.ToString("N0").PadLeft(12) + "    " + info.Name);
            }

            Console.WriteLine();
            Console.WriteLine(files.Length + " File(s)");
            Console.WriteLine(dirs.Length + " Dir(s)");
            Console.WriteLine();
        }
    }
}
