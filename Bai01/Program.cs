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
            var rand = new Random();
            int[] a = new int[n];
            for (int i = 0; i < n; i++)
                a[i] = rand.Next(minVal, maxVal + 1);
            return a;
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
        
        //Kiểm tra số chính phương
        static bool IsPerfectSquare(int arr)
        {
            if (arr < 2) return false;
            int a = (int)(Math.Sqrt(arr));
            if (a * a == arr) return true;
            return false;
        }

        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            int[] num = CreateRandomArray(n, -1000, 1000);

            //In ra danh sách mảng
            Console.Write("Danh sach mang: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write(num[i] + " ");
            }

            Console.WriteLine();

            //Câu 1: Tính tổng số lẻ trong mảng
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                if (num[i] % 2 != 0) sum = sum + num[i];
            }

            Console.WriteLine("Tong cac so le trong mang: {0}",sum);

            //Câu 2: Đếm số nguyên tố trong mảng
            int count = 0;
            for (int i = 0; i < n; i++)
            { 
                if (IsPrime(num[i])) count++; 
            }

            Console.WriteLine("So luong so nguyen to trong mang: {0}", count);

            //Câu 3: Tìm số chính phương nhỏ nhất
            int? res = null;
            for(int i = 0; i < n; i++)
            {
                if (IsPerfectSquare(num[i]))
                {
                    if (res == null || res.Value > num[i])
                        res = num[i];
                }
            }

            Console.Write("So chinh phuong nho nhat: ");
            if (res == null) Console.WriteLine("-1");
            else Console.WriteLine(res);
        }
    }
}
