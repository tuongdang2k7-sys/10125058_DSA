using System;
class BaiTap4
{
    static void HienThiChan(Node goc)
    {
        if (goc == null) return;
        HienThiChan(goc.Left);
        if (goc.Data % 2 == 0) Console.Write(goc.Data + " ");
        HienThiChan(goc.Right);
    }
    public void Chay()
    {
        Node goc = Node.NhapCay();
        Console.Write("Các nút có giá trị chẵn: ");
        HienThiChan(goc);
        Console.WriteLine();
    }
}