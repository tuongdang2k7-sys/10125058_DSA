using System;
class ThucHanh5
{
    static int LinearSearch(int[] arr, int x)
    {
        for (int i = 0; i < arr.Length; i++)
            if (arr[i] == x) return i;
        return -1;
    }
    static int BinarySearch(int[] arr, int x)
    {
        int dau = 0, cuoi = arr.Length - 1;
        while (dau <= cuoi)
        {
            int giua = (dau + cuoi) / 2;
            if (arr[giua] == x) return giua;
            if (x < arr[giua]) cuoi = giua - 1;
            else dau = giua + 1;
        }
        return -1;
    }
    public void Chay()
    {
        Console.Write("Nhập số phần tử: ");
        int n = int.Parse(Console.ReadLine()!);
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write("arr[" + i + "] = ");
            arr[i] = int.Parse(Console.ReadLine()!);
        }
        Console.Write("Nhập giá trị X cần tìm: ");
        int X = int.Parse(Console.ReadLine()!);
        int vt = LinearSearch(arr, X);
        if (vt == -1) Console.WriteLine("Linear Search: Không tồn tại X trong dãy");
        else Console.WriteLine("Linear Search: X ở vị trí " + vt);
        Array.Sort(arr);
        vt = BinarySearch(arr, X);
        if (vt == -1) Console.WriteLine("Binary Search: Không tồn tại X trong dãy");
        else Console.WriteLine("Binary Search: X ở vị trí " + vt + " (sau khi sắp xếp)");
    }
}