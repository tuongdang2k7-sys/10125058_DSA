using System;
class BaiTap2
{
    static int TinhTong(Node goc)
    {
        if (goc == null) return 0;
        return goc.Data + TinhTong(goc.Left) + TinhTong(goc.Right);
    }
    public void Chay()
    {
        Node goc = Node.NhapCay();
        Console.WriteLine("Tổng giá trị các nút: " + TinhTong(goc));
    }
}