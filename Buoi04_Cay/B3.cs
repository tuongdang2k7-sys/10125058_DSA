using System;
class BaiTap3
{
    static void HienThi(Node goc)
    {
        if (goc == null) return;
        HienThi(goc.Left);
        Console.Write(goc.Data + " ");
        HienThi(goc.Right);
    }
    public void Chay()
    {
        Node goc = Node.NhapCay();
        Console.Write("Giá trị các nút: ");
        HienThi(goc);
        Console.WriteLine();
    }
}