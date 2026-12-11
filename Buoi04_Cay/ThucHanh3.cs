using System;
class ThucHanh3
{
    static void BubbleSort(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
            for (int j = 0; j < arr.Length - 1 - i; j++)
                if (arr[j] > arr[j + 1])
                {
                    int tam = arr[j]; arr[j] = arr[j + 1]; arr[j + 1] = tam;
                }
    }
    static void SelectionSort(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < arr.Length; j++)
                if (arr[j] < arr[min]) min = j;
            int tam = arr[i]; arr[i] = arr[min]; arr[min] = tam;
        }
    }
    static void InsertionSort(int[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
        {
            int x = arr[i];
            int j = i - 1;
            while (j >= 0 && arr[j] > x)
            {
                arr[j + 1] = arr[j];
                j--;
            }
            arr[j + 1] = x;
        }
    }
    static void InMang(int[] arr)
    {
        foreach (int x in arr) Console.Write(x + " ");
        Console.WriteLine();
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
        int[] a = (int[])arr.Clone();
        BubbleSort(a);
        Console.Write("Bubble Sort:    "); InMang(a);
        a = (int[])arr.Clone();
        SelectionSort(a);
        Console.Write("Selection Sort: "); InMang(a);
        a = (int[])arr.Clone();
        InsertionSort(a);
        Console.Write("Insertion Sort: "); InMang(a);
    }
}