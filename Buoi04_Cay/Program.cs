using System;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            Console.WriteLine("    \nBài tập cuối chương 6: CÂY");
            Console.WriteLine("1.  Bài tập 1: Đếm số nút");
            Console.WriteLine("2.  Bài tập 2: Tính tổng giá trị các nút");
            Console.WriteLine("3.  Bài tập 3: Hiển thị giá trị các nút");
            Console.WriteLine("4.  Bài tập 4: Hiển thị các nút có giá trị chẵn");
            Console.WriteLine("5.  Bài tập 5: Đếm các nút có giá trị chẵn");
            Console.WriteLine("6.  Bài tập 6: Đếm số con của một nút");
            Console.WriteLine("7.  Bài tập 7: Hiển thị cây con trái của một nút");
            Console.WriteLine("8.  Bài tập 8: Duyệt cây (NLR, LNR, LRN)");
            Console.WriteLine("    \nBài tập cuối sách: CÀI ĐẶT CẤU TRÚC CÂY");
            Console.WriteLine("9.  Bài 3: Sắp xếp dãy số nguyên");
            Console.WriteLine("10. Bài 4: Quản lý sinh viên (sắp xếp)");
            Console.WriteLine("11. Bài 5: Tìm kiếm trong dãy số");
            Console.WriteLine("12. Bài 6: Quản lý sinh viên (tìm kiếm + cây nhị phân)");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn: ");
            int chon = int.Parse(Console.ReadLine()!);
            Console.WriteLine();
            switch (chon)
            {
                case 1: new BaiTap1().Chay(); break;
                case 2: new BaiTap2().Chay(); break;
                case 3: new BaiTap3().Chay(); break;
                case 4: new BaiTap4().Chay(); break;
                case 5: new BaiTap5().Chay(); break;
                case 6: new BaiTap6().Chay(); break;
                case 7: new BaiTap7().Chay(); break;
                case 8: new BaiTap8().Chay(); break;
                case 9: new ThucHanh3().Chay(); break;
                case 10: new ThucHanh4().Chay(); break;
                case 11: new ThucHanh5().Chay(); break;
                case 12: new ThucHanh6().Chay(); break;
                case 0: return;
                default: Console.WriteLine("Lựa chọn không hợp lệ"); break;
            }
        }
    }
}