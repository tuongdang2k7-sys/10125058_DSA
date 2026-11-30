Input : Một mảng số nguyên nums gồm \(n\) phần tử chưa được sắp xếp.
Output: Mảng số nguyên nums đã được sắp xếp theo thứ tự tăng dần.
 Xác định giải thuật: Insertion Sort
 MÃ GIẢ
 HÀM sapXepChen(mảng A):
    n = độDài(A)

    VỚI i TỪ 1 ĐẾN (n - 1):
        key = A[i]
        J = i - 1

        
        TRONG KHI (j >= 0 VÀ A[j] > key) THỰC HIỆN:
            A[j + 1] = A[j]
            j = j - 1
        KẾT THÚC VÒNG LẶP
        
        A[j + 1] = key
    KẾT THÚC VÒNG LẶP

    TRẢ VỀ A
KẾT THÚC HÀM

DEMO

Giả sử mảng đầu vào là: A = [5, 2, 4, 6, 1] (kích thước \(n = 5\)).
• Ban đầu: [5 | 2, 4, 6, 1] (Phần tử 5 coi như đã xếp xong).
• Bước 1 (\(i = 1\)): Lấy key = 2. So sánh với 5 thấy 5 > 2 \(\rightarrow \) đẩy 5 sang phải, chèn 2 lên đầu.
\(\rightarrow \) Mảng thành: [2, 5 | 4, 6, 1].
• Bước 2 (\(i = 2\)): Lấy key = 4. So sánh với 5 (5 > 4, đẩy 5 sang phải), so sánh với 2 (2 < 4, dừng lại) \(\rightarrow \) chèn 4 vào giữa 2 và 5.
\(\rightarrow \) Mảng thành: [2, 4, 5 | 6, 1].
• Bước 3 (\(i = 3\)): Lấy key = 6. So sánh với 5 (5 < 6, dừng lại ngay) \(\rightarrow \) 6 giữ nguyên vị trí.
\(\rightarrow \) Mảng thành: [2, 4, 5, 6 | 1].
• Bước 4 (\(i = 4\)): Lấy key = 1. Lần lượt đẩy 6, 5, 4, 2 sang phải vì đều lớn hơn 1 \(\rightarrow \) chèn 1 vào đầu mảng.
\(\rightarrow \) Mảng thành: [1, 2, 4, 5, 6].
Kết quả cuối cùng: [1, 2, 4, 5, 6]




CODE
#include <iostream>
#include <vector>

using namespace std;

class Solution {
public:
    vector<int> sortArray(vector<int>& nums) {
        int n = nums.size();

        
        for (int i = 1; i < n; i++) {
            int key = nums[i]; // Lưu giá trị phần tử cần chèn
            int j = i - 1;

            
            while (j >= 0 && nums[j] > key) {
                nums[j + 1] = nums[j];
                j--;
            }

            
            nums[j + 1] = key;
        }

        return nums;
    }
};


int main() {
    Solution sol;
    vector<int> arr = {5, 2, 4, 6, 1};

    cout << "Mang ban dau: ";
    for (int x : arr) {
        cout << x << " ";
    }
    cout << endl;

    vector<int> sortedArr = sol.sortArray(arr);

    cout << "Mang sau khi sap xep: ";
    for (int x : sortedArr) {
        cout << x << " ";
    }
    cout << endl;

    return 0;
}



