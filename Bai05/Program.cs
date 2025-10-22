using System;
using System.Collections.Generic;
using System.Linq;

namespace DaiPhu
{
    abstract class BatDongSan
    {
        public string DiaDiem { get; set; }
        public double GiaBan { get; set; }
        public double DienTich { get; set; }

        public BatDongSan(string diaDiem, double giaBan, double dienTich)
        {
            DiaDiem = diaDiem;
            GiaBan = giaBan;
            DienTich = dienTich;
        }

        public abstract void Xuat();
    }

    class KhuDat : BatDongSan
    {
        public KhuDat(string diaDiem, double giaBan, double dienTich)
            : base(diaDiem, giaBan, dienTich) { }

        public override void Xuat()
        {
            Console.WriteLine($"[Khu đất] Địa điểm: {DiaDiem} | Giá: {GiaBan:N0} | Diện tích: {DienTich} m²");
        }
    }

    class NhaPho : BatDongSan
    {
        public int NamXayDung { get; set; }
        public int SoTang { get; set; }

        public NhaPho(string diaDiem, double giaBan, double dienTich, int namXayDung, int soTang)
            : base(diaDiem, giaBan, dienTich)
        {
            NamXayDung = namXayDung;
            SoTang = soTang;
        }

        public override void Xuat()
        {
            Console.WriteLine($"[Nhà phố] Địa điểm: {DiaDiem} | Giá: {GiaBan:N0} | Diện tích: {DienTich} m² | Năm XD: {NamXayDung} | Số tầng: {SoTang}");
        }
    }

    class ChungCu : BatDongSan
    {
        public int Tang { get; set; }

        public ChungCu(string diaDiem, double giaBan, double dienTich, int tang)
            : base(diaDiem, giaBan, dienTich)
        {
            Tang = tang;
        }

        public override void Xuat()
        {
            Console.WriteLine($"[Chung cư] Địa điểm: {DiaDiem} | Giá: {GiaBan:N0} | Diện tích: {DienTich} m² | Tầng: {Tang}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<BatDongSan> ds = new List<BatDongSan>();

            Console.Write("Nhập số lượng bất động sản: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhập thông tin bất động sản thứ {i + 1} ---");
                Console.WriteLine("Chọn loại (1: Khu đất, 2: Nhà phố, 3: Chung cư): ");
                int loai = int.Parse(Console.ReadLine());

                Console.Write("Địa điểm: ");
                string diaDiem = Console.ReadLine();
                Console.Write("Giá bán (VND): ");
                double gia = double.Parse(Console.ReadLine());
                Console.Write("Diện tích (m²): ");
                double dienTich = double.Parse(Console.ReadLine());

                if (loai == 1)
                {
                    ds.Add(new KhuDat(diaDiem, gia, dienTich));
                }
                else if (loai == 2)
                {
                    Console.Write("Năm xây dựng: ");
                    int nam = int.Parse(Console.ReadLine());
                    Console.Write("Số tầng: ");
                    int tang = int.Parse(Console.ReadLine());
                    ds.Add(new NhaPho(diaDiem, gia, dienTich, nam, tang));
                }
                else if (loai == 3)
                {
                    Console.Write("Tầng: ");
                    int tang = int.Parse(Console.ReadLine());
                    ds.Add(new ChungCu(diaDiem, gia, dienTich, tang));
                }
            }

            Console.WriteLine("\n=== DANH SÁCH BẤT ĐỘNG SẢN ===");
            for (int i = 0; i < ds.Count; i++)
            {
                ds[i].Xuat();
            }

            double tongKhuDat = ds.OfType<KhuDat>().Sum(x => x.GiaBan);
            double tongNhaPho = ds.OfType<NhaPho>().Sum(x => x.GiaBan);
            double tongChungCu = ds.OfType<ChungCu>().Sum(x => x.GiaBan);

            Console.WriteLine("\n=== TỔNG GIÁ BÁN ===");
            Console.WriteLine($"Khu đất: {tongKhuDat:N0} VND");
            Console.WriteLine($"Nhà phố: {tongNhaPho:N0} VND");
            Console.WriteLine($"Chung cư: {tongChungCu:N0} VND");

            Console.WriteLine("\n=== DANH SÁCH ĐẶC BIỆT ===");
            Console.WriteLine("Khu đất có diện tích > 100m²:");
            List<KhuDat> dsKhuDat = ds.OfType<KhuDat>().Where(x => x.DienTich > 100).ToList();
            for (int i = 0; i < dsKhuDat.Count; i++)
            {
                dsKhuDat[i].Xuat();
            }

            Console.WriteLine("\nNhà phố có diện tích > 60m² và năm XD >= 2019:");
            List<NhaPho> dsNhaPho = ds.OfType<NhaPho>().Where(x => x.DienTich > 60 && x.NamXayDung >= 2019).ToList();
            for (int i = 0; i < dsNhaPho.Count; i++)
            {
                dsNhaPho[i].Xuat();
            }

            Console.WriteLine("\n=== TÌM KIẾM BẤT ĐỘNG SẢN ===");
            Console.Write("Nhập chuỗi địa điểm cần tìm: ");
            string key = Console.ReadLine().ToLower();
            Console.Write("Nhập giá tối đa: ");
            double giaTK = double.Parse(Console.ReadLine());
            Console.Write("Nhập diện tích tối thiểu: ");
            double dtTK = double.Parse(Console.ReadLine());

            List<BatDongSan> ketQua = new List<BatDongSan>();
            for (int i = 0; i < ds.Count; i++)
            {
                BatDongSan bds = ds[i];
                bool laNhaPhoHoacChungCu = (bds is NhaPho) || (bds is ChungCu);
                bool diaDiemHop = bds.DiaDiem.ToLower().Contains(key);
                bool giaHop = bds.GiaBan <= giaTK;
                bool dtHop = bds.DienTich >= dtTK;

                if (laNhaPhoHoacChungCu && diaDiemHop && giaHop && dtHop)
                {
                    ketQua.Add(bds);
                }
            }

            Console.WriteLine("\n=== KẾT QUẢ TÌM KIẾM ===");
            if (ketQua.Count == 0)
            {
                Console.WriteLine("Không có kết quả phù hợp.");
            }
            else
            {
                for (int i = 0; i < ketQua.Count; i++)
                {
                    ketQua[i].Xuat();
                }
            }
        }
    }
}
