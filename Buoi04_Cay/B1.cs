using System;
class BaiTap1
{
    static int DemNut(Node goc)
    {
        if (goc == null) return 0;
        return 1 + DemNut(goc.Left) + DemNut(goc.Right);
    }
    public void Chay()
    {
        Node goc = Node.NhapCay();
        Console.WriteLine("Số nút: " + DemNut(goc));
    }
}