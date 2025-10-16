using System.Diagnostics.CodeAnalysis;
using System;
using System.Runtime.InteropServices;

namespace Bai01
{
    internal class Program
    {
        //Tạo mảng random
        static int[] CreateRandomArray(int n, int minVal, int maxVal)
        {
            Random rand = new Random();
            int[] a = new int[n];
            for (int i = 0; i < n; i++)
                a[i] = rand.Next(minVal, maxVal);
            return a;
        }

        static void ExportArray(int n, int[] num)
        {
            for (int i = 0; i < n; i++)
            {
                Console.Write(num[i] + " ");
            }

            Console.WriteLine();
        }


        static int SumOddNum(int n, int[] num)
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                if (num[i] % 2 != 0) sum = sum + num[i];
            }
            return sum;
        }
            
        //Kiểm tra số nguyên tố
        static bool IsPrime(int arr)
        {
            if (arr < 2) return false;
            for (int j = 2; j <= Math.Sqrt(arr); j++)
            {
                if (arr % j == 0)
                {
                    return false;
                }
            }
            return true;
        }
        
        static int CountPrime(int n, int[] num)
        {
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (IsPrime(num[i])) count++;
            }
            return count;
        }

        //Kiểm tra số chính phương
        static bool IsPerfectSquare(int arr)
        {
            if (arr < 2) return false;
            int a = (int)(Math.Sqrt(arr));
            if (a * a == arr) return true;
            return false;
        }

        static int MinPerfectSquare(int n, int[] num)
        {
            int? res = null;
            for (int i = 0; i < n; i++)
            {
                if (IsPerfectSquare(num[i]))
                {
                    if (res == null || res.Value > num[i])
                        res = num[i];
                }
            }

            if (res == null) return -1;
            return (int) res;
        }
        static void Main(string[] args)
        {
            int n;
            while (true)
            {
                Console.Write("Nhap n (n >= 0): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out n) && n >= 0)
                    break;
                Console.Write("Dau vao khong lop le. ");
            }


            int[] num = CreateRandomArray(n, -1000, 1000);
                
            //In ra danh sách mảng
            Console.Write("Danh sach mang: ");
            ExportArray(n, num);

            //Câu 1: Tính tổng số lẻ trong mảng
            Console.WriteLine("Tong cac so le trong mang: {0}", SumOddNum(n, num));

            //Câu 2: Đếm số nguyên tố trong mảng
            Console.WriteLine("So luong so nguyen to trong mang: {0}", CountPrime(n, num));

            //Câu 3: Tìm số chính phương nhỏ nhất            
            Console.Write("So chinh phuong nho nhat: {0}", MinPerfectSquare(n, num));
        }
    }
}
