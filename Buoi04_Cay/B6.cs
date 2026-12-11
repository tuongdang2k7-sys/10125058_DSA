using System;
class BaiTap6
{
    public void Chay()
    {
        Node goc = Node.NhapCay();
        Console.Write("Nhập giá trị nút cần xét: ");
        int x = int.Parse(Console.ReadLine()!);

        Node nut = Node.Tim(goc, x);
        if (nut == null)
        {
            Console.WriteLine("Không có nút này trên cây");
            return;
        }
        int dem = 0;
        if (nut.Left != null) dem++;
        if (nut.Right != null) dem++;
        Console.WriteLine("Nút " + x + " có " + dem + " con");
    }
}