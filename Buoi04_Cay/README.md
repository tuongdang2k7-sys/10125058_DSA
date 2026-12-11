
 # Buoi04_Cay

- Họ tên: Nguyễn Xuân Đạt
- MSV: 12425011
- Lớp: 124251

## Bài đã làm

### Bài tập cuối chương 6

| Bài | Nội dung |
|---|---|
| 1 | Đếm số nút: Cài đặt thuật toán đếm số nút trên cây nhị phân |
| 2 | Tính tổng giá trị: Cài đặt thuật toán tính tổng giá trị các nút trên cây nhị phân |
| 3 | Hiển thị giá trị các nút: Cài đặt thuật toán hiển thị giá trị các nút trên cây nhị phân |
| 4 | Hiển thị các nút chẵn: Cài đặt thuật toán hiển thị giá trị các nút có giá trị chẵn trên cây nhị phân |
| 5 | Đếm các nút chẵn: Cài đặt thuật toán đếm giá trị các nút có giá trị chẵn trên cây nhị phân |
| 6 | Đếm số con của một nút: Cài đặt thuật toán đếm số con của một nút trên cây nhị phân |
| 7 | Hiển thị cây con trái: Cài đặt thuật toán hiển thị giá trị các nút trên cây con trái của một nút trên cây nhị phân |
| 8 | Duyệt cây: Cài đặt thuật toán duyệt cây nhị phân theo các thứ tự (NLR, LNR, LRN) |

### Bài tập cuối sách - Bài 4: CÀI ĐẶT CẤU TRÚC CÂY

| Bài | Nội dung |
|---|---|
| 3 | Sắp xếp dãy số nguyên: Nhập một mảng số nguyên từ bàn phím, sắp xếp mảng theo thứ tự tăng dần bằng Bubble Sort, Insertion Sort hoặc Selection Sort và in kết quả ra màn hình |
| 4 | Quản lý sinh viên (sắp xếp): Xây dựng danh sách sinh viên gồm Mã sinh viên, Tên, Ngày sinh, Quê quán, Lớp, ĐiểmTB; nhập danh sách, hiển thị danh sách và sắp xếp theo Tên (alphabet), MaSV (tăng dần), ĐiểmTB (giảm dần) |
| 5 | Tìm kiếm trong dãy số: Nhập một dãy số nguyên và giá trị X cần tìm, thực hiện tìm bằng Linear Search hoặc Binary Search (nếu mảng đã sắp xếp), in ra vị trí tìm thấy hoặc thông báo không tồn tại |
| 6 | Quản lý sinh viên (tìm kiếm + cây nhị phân): Xây dựng lại danh sách sinh viên như Bài 4, in danh sách sinh viên có ĐiểmTB > 7, xây dựng cây nhị phân tìm kiếm (BST) theo MaSV và cho phép tìm kiếm nhanh sinh viên theo MaSV trong cây |

## Lệnh chạy

### Bài tập cuối chương 6

```bash
dotnet run 1
dotnet run 2
dotnet run 3
dotnet run 4
dotnet run 5
dotnet run 6
dotnet run 7
dotnet run 8
```

### Bài tập cuối sách - Bài 4: CÀI ĐẶT CẤU TRÚC CÂY

```bash
dotnet run 9
dotnet run 10
dotnet run 11
dotnet run 12
```

## Kết quả chạy

### Bài tập cuối chương 6

### Bài 1

```csharp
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
```

#### Kết quả 

```text
Chọn: 1

Nhập các số cách nhau bởi dấu cách: 50 70 30 20 45 65 80
Số nút: 7
```

### Bài 2

```csharp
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
```

#### Kết quả

```text
Chọn: 2

Nhập các số cách nhau bởi dấu cách: 50 30 70 20 45 65 80
Tổng giá trị các nút: 360
```

### Bài 3

```csharp
using System;
using System.Collections.Generic;
namespace Buoi03_Stack_Queue
{
    class Bai3
    {
        public static void Run()
        {
            Stack<string> st = new Stack<string>();
            Console.WriteLine("Mô Phỏng Function Call Stack");
            st.Push("Main");
            Console.WriteLine("Gọi hàm Main");
            st.Push("HamA");
            Console.WriteLine("Gọi hàm HamA");
            st.Push("HamB");
            Console.WriteLine("Gọi hàm HamB");
            Console.WriteLine("\nCác hàm đang hoạt động:");
            foreach (string x in st)
            {
                Console.WriteLine(x);
            }
            Console.WriteLine("\nQuá trình kết thúc:");
            Console.WriteLine("Kết thúc hàm: " + st.Pop());
            Console.WriteLine("Kết thúc hàm: " + st.Pop());
            Console.WriteLine("Kết thúc hàm: " + st.Pop());
            Console.WriteLine("\nNhấn Enter để quay lại menu");
            Console.ReadLine();
        }
    }
}using System;
class BaiTap3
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
        Console.Write("Giá trị các nút: ");
        HienThi(goc);
        Console.WriteLine();
    }
}
```

#### Kết quả 

```text
Chọn: 3

Nhập các số cách nhau bởi dấu cách: 50 30 70 20 45 65 80
Giá trị các nút: 20 30 45 50 65 70 80
```

### Bài 4

```csharp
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
```

#### Kết quả 

```text
Chọn: 4

Nhập các số cách nhau bởi dấu cách: 50 30 70 20 45 65 80
Các nút có giá trị chẵn: 20 30 50 70 80
```

### Bài 5

```csharp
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
```

#### Kết quả

```text
Chọn: 5

Nhập các số cách nhau bởi dấu cách: 50 30 70 20 45 65 80
Số nút có giá trị chẵn: 5
```

### Bài 6

```csharp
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
```

#### Kết quả

```text
Chọn: 6

Nhập các số cách nhau bởi dấu cách: 50 30 70 20 45 65 80
Nhập giá trị nút cần xét: 30
Nút 30 có 2 con
```

### Bài 7

```csharp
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
```

#### Kết quả

```text
Chọn: 7

Nhập các số cách nhau bởi dấu cách: 50 30 70 20 45 65 80
Nhập giá trị nút cần xét: 50
Các nút trên cây con trái của 50: 20 30 45
```

### Bài 8

```csharp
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
``` 

#### Kết quả

```text
Chọn: 8

Nhập các số cách nhau bởi dấu cách: 50 30 70 20 45 65 80
NLR: 50 30 20 45 70 65 80
LNR: 20 30 45 50 65 70 80
LRN: 20 45 30 65 80 70 50
```

---

### Bài tập cuối sách - Bài 4: CÀI ĐẶT CẤU TRÚC CÂY

### Bài 3 - Sắp xếp dãy số nguyên

```csharp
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
```

#### Kết quả

```text
Chọn: 9

Nhập số phần tử: 6
arr[0] = 64
arr[1] = 25
arr[2] = 12
arr[3] = 22
arr[4] = 11
arr[5] = 90
Bubble Sort:    11 12 22 25 64 90
Selection Sort: 11 12 22 25 64 90
Insertion Sort: 11 12 22 25 64 90
```

### Bài 4 - Quản lý sinh viên (sắp xếp)

```csharp
using System;
class ThucHanh4
{
    static SinhVien[] NhapDanhSach()
    {
        Console.Write("Nhập số sinh viên: ");
        int n = int.Parse(Console.ReadLine()!);
        SinhVien[] ds = new SinhVien[n];
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("--- Sinh viên thứ " + (i + 1) + " ---");
            Console.Write("Mã sinh viên: "); ds[i].MaSV = int.Parse(Console.ReadLine()!);
            Console.Write("Tên: "); ds[i].Ten = Console.ReadLine()!;
            Console.Write("Ngày sinh: "); ds[i].NgaySinh = Console.ReadLine()!;
            Console.Write("Quê quán: "); ds[i].QueQuan = Console.ReadLine()!;
            Console.Write("Lớp: "); ds[i].Lop = Console.ReadLine()!;
            Console.Write("Điểm TB: "); ds[i].DiemTB = double.Parse(Console.ReadLine()!);
        }
        return ds;
    }
    static void HienThi(SinhVien[] ds)
    {
        foreach (SinhVien sv in ds)
            Console.WriteLine(sv.MaSV + " | " + sv.Ten + " | " + sv.NgaySinh + " | "
                              + sv.QueQuan + " | " + sv.Lop + " | " + sv.DiemTB);
    }
    static void DoiCho(SinhVien[] ds, int i, int j)
    {
        SinhVien tam = ds[i]; ds[i] = ds[j]; ds[j] = tam;
    }
    static void SapXepTheoTen(SinhVien[] ds)   
    {
        for (int i = 0; i < ds.Length - 1; i++)
            for (int j = 0; j < ds.Length - 1 - i; j++)
                if (string.Compare(ds[j].Ten, ds[j + 1].Ten) > 0)
                    DoiCho(ds, j, j + 1);
    }
    static void SapXepTheoMaSV(SinhVien[] ds)   
    {
        for (int i = 0; i < ds.Length - 1; i++)
            for (int j = 0; j < ds.Length - 1 - i; j++)
                if (ds[j].MaSV > ds[j + 1].MaSV)
                    DoiCho(ds, j, j + 1);
    }
    static void SapXepTheoDiem(SinhVien[] ds)   
    {
        for (int i = 0; i < ds.Length - 1; i++)
            for (int j = 0; j < ds.Length - 1 - i; j++)
                if (ds[j].DiemTB < ds[j + 1].DiemTB)
                    DoiCho(ds, j, j + 1);
    }
    public void Chay()
    {
        SinhVien[] ds = NhapDanhSach();
        Console.WriteLine("\n== Danh sách sinh viên ==");
        HienThi(ds);
        SapXepTheoTen(ds);
        Console.WriteLine("\n== Sắp xếp theo Tên (alphabet) ==");
        HienThi(ds);
        SapXepTheoMaSV(ds);
        Console.WriteLine("\n== Sắp xếp theo Mã sinh viên (tăng dần) ==");
        HienThi(ds);
        SapXepTheoDiem(ds);
        Console.WriteLine("\n== Sắp xếp theo Điểm TB (giảm dần) ==");
        HienThi(ds);
    }
}
```

#### Kết quả

```text
Chọn: 10

Nhập số sinh viên: 3
--- Sinh viên thứ 1 ---
Mã sinh viên: 12425001
Tên: Nguyễn Xuân Trí
Ngày sinh: 17/07/2007
Quê quán: Hà Nội
Lớp: 124251
Điểm TB: 9.0
--- Sinh viên thứ 2 ---
Mã sinh viên: 12425002
Tên: Đào Văn Hào
Ngày sinh: 12/02/2007
Quê quán: Hưng Yên
Lớp: 124251
Điểm TB: 8.5
--- Sinh viên thứ 3 ---
Mã sinh viên: 12425003
Tên: Nguyễn Xuân Đạt
Ngày sinh: 17/06/2007
Quê quán: Hà Nội
Lớp: 124251
Điểm TB: 10

== Danh sách sinh viên ==
12425001 | Nguyễn Xuân Trí | 17/07/2007 | Hà Nội | 124251 | 9
12425002 | Đào Văn Hào | 12/02/2007 | Hưng Yên | 124251 | 8.5
12425003 | Nguyễn Xuân Đạt | 17/06/2007 | Hà Nội | 124251 | 10

== Sắp xếp theo Tên (alphabet) ==
12425002 | Đào Văn Hào | 12/02/2007 | Hưng Yên | 124251 | 8.5
12425003 | Nguyễn Xuân Đạt | 17/06/2007 | Hà Nội | 124251 | 10
12425001 | Nguyễn Xuân Trí | 17/07/2007 | Hà Nội | 124251 | 9

== Sắp xếp theo Mã sinh viên (tăng dần) ==
12425001 | Nguyễn Xuân Trí | 17/07/2007 | Hà Nội | 124251 | 9
12425002 | Đào Văn Hào | 12/02/2007 | Hưng Yên | 124251 | 8.5
12425003 | Nguyễn Xuân Đạt | 17/06/2007 | Hà Nội | 124251 | 10

== Sắp xếp theo Điểm TB (giảm dần) ==
12425003 | Nguyễn Xuân Đạt | 17/06/2007 | Hà Nội | 124251 | 10
12425001 | Nguyễn Xuân Trí | 17/07/2007 | Hà Nội | 124251 | 9
12425002 | Đào Văn Hào | 12/02/2007 | Hưng Yên | 124251 | 8.5
```

### Bài 5 - Tìm kiếm trong dãy số

```csharp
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
```

#### Kết quả 

```text
Chọn: 11

Nhập số phần tử: 6
arr[0] = 15
arr[1] = 8
arr[2] = 42
arr[3] = 23
arr[4] = 4
arr[5] = 16
Nhập giá trị X cần tìm: 23
Linear Search: X ở vị trí 3
Binary Search: X ở vị trí 4 (sau khi sắp xếp)
```

### Bài 6 - Quản lý sinh viên (tìm kiếm + cây nhị phân)

```csharp
using System;
class NodeSV
{
    public SinhVien Data;
    public NodeSV Left, Right;
    public NodeSV(SinhVien sv) { Data = sv; }
}
class ThucHanh6
{
    static SinhVien[] NhapDanhSach()
    {
        Console.Write("Nhập số sinh viên: ");
        int n = int.Parse(Console.ReadLine()!);
        SinhVien[] ds = new SinhVien[n];
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("--- Sinh viên thứ " + (i + 1) + " ---");
            Console.Write("Mã sinh viên: "); ds[i].MaSV = int.Parse(Console.ReadLine()!);
            Console.Write("Tên: "); ds[i].Ten = Console.ReadLine()!;
            Console.Write("Ngày sinh: "); ds[i].NgaySinh = Console.ReadLine()!;
            Console.Write("Quê quán: "); ds[i].QueQuan = Console.ReadLine()!;
            Console.Write("Lớp: "); ds[i].Lop = Console.ReadLine()!;
            Console.Write("Điểm TB: "); ds[i].DiemTB = double.Parse(Console.ReadLine()!);
        }
        return ds;
    }
    static void InMotSV(SinhVien sv)
    {
        Console.WriteLine(sv.MaSV + " | " + sv.Ten + " | " + sv.NgaySinh + " | " + sv.QueQuan + " | " + sv.Lop + " | " + sv.DiemTB);
    }
    static void SapXepTheoMaSV(SinhVien[] ds)
    {
        for (int i = 0; i < ds.Length - 1; i++)
            for (int j = 0; j < ds.Length - 1 - i; j++)
                if (ds[j].MaSV > ds[j + 1].MaSV)
                {
                    SinhVien tam = ds[j]; ds[j] = ds[j + 1]; ds[j + 1] = tam;
                }
    }
    static NodeSV Them(NodeSV goc, SinhVien sv)
    {
        if (goc == null) return new NodeSV(sv);
        if (sv.MaSV < goc.Data.MaSV) goc.Left = Them(goc.Left, sv);
        else if (sv.MaSV > goc.Data.MaSV) goc.Right = Them(goc.Right, sv);
        return goc;
    }
    static NodeSV Tim(NodeSV goc, int ma)
    {
        if (goc == null || goc.Data.MaSV == ma) return goc;
        if (ma < goc.Data.MaSV) return Tim(goc.Left, ma);
        return Tim(goc.Right, ma);
    }
    static void DuyetLNR(NodeSV goc)
    {
        if (goc == null) return;
        DuyetLNR(goc.Left);
        InMotSV(goc.Data);
        DuyetLNR(goc.Right);
    }
    public void Chay()
    {
        SinhVien[] ds = NhapDanhSach();
        Console.WriteLine("\n== Sinh viên có Điểm TB > 7 ==");
        foreach (SinhVien sv in ds)
            if (sv.DiemTB > 7) InMotSV(sv);
        SapXepTheoMaSV(ds);
        NodeSV goc = null;
        foreach (SinhVien sv in ds) goc = Them(goc, sv);
        Console.WriteLine("\n== Duyệt cây (Mã sinh viên tăng dần) ==");
        DuyetLNR(goc);
        Console.Write("\nNhập mã sinh viên cần tìm: ");
        int ma = int.Parse(Console.ReadLine()!);
        NodeSV kq = Tim(goc, ma);
        if (kq == null) Console.WriteLine("Không tìm thấy sinh viên");
        else InMotSV(kq.Data);
    }
}
```

#### Kết quả 

```text
Chọn: 12

Nhập số sinh viên: 3
--- Sinh viên thứ 1 ---
Mã sinh viên: 12425001
Tên: Đào Trí Khiêm
Ngày sinh: 12/02/2007
Quê quán: Hà Nội
Lớp: 124251
Điểm TB: 7.8
--- Sinh viên thứ 2 ---
Mã sinh viên: 12425033
Tên: Nguyễn Văn Hào
Ngày sinh: 13/03/2007
Quê quán: Hưng Yên
Lớp: 124251
Điểm TB: 8.5
--- Sinh viên thứ 3 ---
Mã sinh viên: 12425011
Tên: Nguyễn Xuân Đạt
Ngày sinh: 17/06/2007
Quê quán: Hà Nội
Lớp: 124251
Điểm TB: 10

== Sinh viên có Điểm TB > 7 ==
12425001 | Đào Trí Khiêm  | 12/02/2007 | Hà Nội | 124251 | 7.8
12425033 | Nguyễn Văn Hào | 13/03/2007 | Hưng Yên | 124251 | 8.5
12425011 | Nguyễn Xuân Đạt  | 17/06/2007 | Hà Nội | 124251 | 10

== Duyệt cây (Mã sinh viên tăng dần) ==
12425001 | Đào Trí Khiêm  | 12/02/2007 | Hà Nội | 124251 | 7.8
12425011 | Nguyễn Xuân Đạt  | 17/06/2007 | Hà Nội | 124251 | 10
12425033 | Nguyễn Văn Hào | 13/03/2007 | Hưng Yên | 124251 | 8.5

Nhập mã sinh viên cần tìm: 12425011
12425011 | Nguyễn Xuân Đạt  | 17/06/2007 | Hà Nội | 124251 | 10
```








