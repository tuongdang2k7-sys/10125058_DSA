using System;
class Node
{
    public int Data;
    public Node Left, Right;
    public Node(int x) { Data = x; }
    public static Node Them(Node goc, int x)
    {
        if (goc == null) return new Node(x);
        if (x < goc.Data) goc.Left = Them(goc.Left, x);
        else if (x > goc.Data) goc.Right = Them(goc.Right, x);
        return goc;
    }
    public static Node Tim(Node goc, int x)
    {
        if (goc == null || goc.Data == x) return goc;
        if (x < goc.Data) return Tim(goc.Left, x);
        return Tim(goc.Right, x);
    }
    public static Node NhapCay()
    {
        Console.Write("Nhập các số cách nhau bởi dấu cách: ");
        string[] s = Console.ReadLine()!.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        Node goc = null;
        foreach (string t in s) goc = Them(goc, int.Parse(t));
        return goc;
    }
}
struct SinhVien
{
    public int MaSV;
    public string Ten, NgaySinh, QueQuan, Lop;
    public double DiemTB;
}