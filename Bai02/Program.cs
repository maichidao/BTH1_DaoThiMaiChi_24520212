using System;

namespace Bai02
{
    internal class Program
    {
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

        static void Main(string[] args)
        {
            int n = Convert.ToInt16(Console.ReadLine());

            //Tính tổng số nguyên tố nhỏ hơn n
            int sum = 0;
            for (int i = 0; i < n; i++)
                if (IsPrime(i)) sum += i;
            
            Console.WriteLine("Tong cac so nguyen to: {0}", sum);
        }
    }
}
