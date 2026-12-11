using System;
class BaiTap5
{
    static int DemChan(Node goc)
    {
        if (goc == null) return 0;
        int dem = DemChan(goc.Left) + DemChan(goc.Right);
        if (goc.Data % 2 == 0) dem++;
        return dem;
    }
    public void Chay()
    {
        Node goc = Node.NhapCay();
        Console.WriteLine("Số nút có giá trị chẵn: " + DemChan(goc));
    }
}