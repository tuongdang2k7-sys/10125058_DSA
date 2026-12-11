using System;
class BaiTap7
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
        Console.Write("Nhập giá trị nút cần xét: ");
        int x = int.Parse(Console.ReadLine()!);
        Node nut = Node.Tim(goc, x);
        if (nut == null)
        {
            Console.WriteLine("Không có nút này trên cây");
            return;
        }

        Console.Write("Các nút trên cây con trái của " + x + ": ");
        HienThi(nut.Left);
        Console.WriteLine();
    }
}