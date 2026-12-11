using System;
class NodeSV
{
    public SinhVien Data;
    public NodeSV Left, Right;
    public NodeSV(SinhVien sv) { Data = sv; }
}
class ThucHanh6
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
    static void InMotSV(SinhVien sv)
    {
        Console.WriteLine(sv.MaSV + " | " + sv.Ten + " | " + sv.NgaySinh + " | " + sv.QueQuan + " | " + sv.Lop + " | " + sv.DiemTB);
    }
    static void SapXepTheoMaSV(SinhVien[] ds)
    {
        for (int i = 0; i < ds.Length - 1; i++)
            for (int j = 0; j < ds.Length - 1 - i; j++)
                if (ds[j].MaSV > ds[j + 1].MaSV)
                {
                    SinhVien tam = ds[j]; ds[j] = ds[j + 1]; ds[j + 1] = tam;
                }
    }
    static NodeSV Them(NodeSV goc, SinhVien sv)
    {
        if (goc == null) return new NodeSV(sv);
        if (sv.MaSV < goc.Data.MaSV) goc.Left = Them(goc.Left, sv);
        else if (sv.MaSV > goc.Data.MaSV) goc.Right = Them(goc.Right, sv);
        return goc;
    }
    static NodeSV Tim(NodeSV goc, int ma)
    {
        if (goc == null || goc.Data.MaSV == ma) return goc;
        if (ma < goc.Data.MaSV) return Tim(goc.Left, ma);
        return Tim(goc.Right, ma);
    }
    static void DuyetLNR(NodeSV goc)
    {
        if (goc == null) return;
        DuyetLNR(goc.Left);
        InMotSV(goc.Data);
        DuyetLNR(goc.Right);
    }
    public void Chay()
    {
        SinhVien[] ds = NhapDanhSach();
        Console.WriteLine("\n== Sinh viên có Điểm TB > 7 ==");
        foreach (SinhVien sv in ds)
            if (sv.DiemTB > 7) InMotSV(sv);
        SapXepTheoMaSV(ds);
        NodeSV goc = null;
        foreach (SinhVien sv in ds) goc = Them(goc, sv);
        Console.WriteLine("\n== Duyệt cây (Mã sinh viên tăng dần) ==");
        DuyetLNR(goc);
        Console.Write("\nNhập mã sinh viên cần tìm: ");
        int ma = int.Parse(Console.ReadLine()!);
        NodeSV kq = Tim(goc, ma);
        if (kq == null) Console.WriteLine("Không tìm thấy sinh viên");
        else InMotSV(kq.Data);
    }
}