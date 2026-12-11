using System;
class ThucHanh4
{
    static SinhVien[] NhapDanhSach()
    {
        Console.Write("Nhập số sinh viên: ");
        int n = int.Parse(Console.ReadLine()!);
        SinhVien[] ds = new SinhVien[n];
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("--- Sinh viên thứ " + (i + 1) + " ---");
            Console.Write("Mã sinh viên: "); ds[i].MaSV = int.Parse(Console.ReadLine()!);
            Console.Write("Tên: "); ds[i].Ten = Console.ReadLine()!;
            Console.Write("Ngày sinh: "); ds[i].NgaySinh = Console.ReadLine()!;
            Console.Write("Quê quán: "); ds[i].QueQuan = Console.ReadLine()!;
            Console.Write("Lớp: "); ds[i].Lop = Console.ReadLine()!;
            Console.Write("Điểm TB: "); ds[i].DiemTB = double.Parse(Console.ReadLine()!);
        }
        return ds;
    }
    static void HienThi(SinhVien[] ds)
    {
        foreach (SinhVien sv in ds)
            Console.WriteLine(sv.MaSV + " | " + sv.Ten + " | " + sv.NgaySinh + " | "
                              + sv.QueQuan + " | " + sv.Lop + " | " + sv.DiemTB);
    }
    static void DoiCho(SinhVien[] ds, int i, int j)
    {
        SinhVien tam = ds[i]; ds[i] = ds[j]; ds[j] = tam;
    }
    static void SapXepTheoTen(SinhVien[] ds)   
    {
        for (int i = 0; i < ds.Length - 1; i++)
            for (int j = 0; j < ds.Length - 1 - i; j++)
                if (string.Compare(ds[j].Ten, ds[j + 1].Ten) > 0)
                    DoiCho(ds, j, j + 1);
    }
    static void SapXepTheoMaSV(SinhVien[] ds)   
    {
        for (int i = 0; i < ds.Length - 1; i++)
            for (int j = 0; j < ds.Length - 1 - i; j++)
                if (ds[j].MaSV > ds[j + 1].MaSV)
                    DoiCho(ds, j, j + 1);
    }
    static void SapXepTheoDiem(SinhVien[] ds)   
    {
        for (int i = 0; i < ds.Length - 1; i++)
            for (int j = 0; j < ds.Length - 1 - i; j++)
                if (ds[j].DiemTB < ds[j + 1].DiemTB)
                    DoiCho(ds, j, j + 1);
    }
    public void Chay()
    {
        SinhVien[] ds = NhapDanhSach();
        Console.WriteLine("\n== Danh sách sinh viên ==");
        HienThi(ds);
        SapXepTheoTen(ds);
        Console.WriteLine("\n== Sắp xếp theo Tên (alphabet) ==");
        HienThi(ds);
        SapXepTheoMaSV(ds);
        Console.WriteLine("\n== Sắp xếp theo Mã sinh viên (tăng dần) ==");
        HienThi(ds);
        SapXepTheoDiem(ds);
        Console.WriteLine("\n== Sắp xếp theo Điểm TB (giảm dần) ==");
        HienThi(ds);
    }
}