using System;
class BaiTap8
{
    static void NLR(Node goc)   
    {
        if (goc == null) return;
        Console.Write(goc.Data + " ");
        NLR(goc.Left);
        NLR(goc.Right);
    }
    static void LNR(Node goc)
    {
        if (goc == null) return;
        LNR(goc.Left);
        Console.Write(goc.Data + " ");
        LNR(goc.Right);
    }
    static void LRN(Node goc)   
    {
        if (goc == null) return;
        LRN(goc.Left);
        LRN(goc.Right);
        Console.Write(goc.Data + " ");
    }
    public void Chay()
    {
        Node goc = Node.NhapCay();
        Console.Write("NLR: "); NLR(goc);
        Console.Write("\nLNR: "); LNR(goc);
        Console.Write("\nLRN: "); LRN(goc);
        Console.WriteLine();
    }
}