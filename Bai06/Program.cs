using System.Diagnostics;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

namespace Bai06
{
    internal class Program
    {
        static void ExportMatrix(int n, int m, int[,] matrix)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write(matrix[i, j] + "\t");
                Console.WriteLine();
            }
        }

        static int getMax(int n, int m, int[,] matrix)
        {
            int max = matrix[0, 0];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (matrix[i, j] > max)
                        max = matrix[i, j];
            return max;
        }
        static int getMin(int n, int m, int[,] matrix)
        {
            int min = matrix[0, 0];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (matrix[i, j] < min)
                        min = matrix[i, j];
            return min;
        }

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

        static int getMaxValueCollum(int n, int m, int[,] matrix)
        {
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (getMax(n, m, matrix) == matrix[i, j])
                        return j;
            return -1;
        }

        static void Main(string[] args)
        {
            int n;
            while (true)
            {
                Console.Write("Nhap so dong (n > 0): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out n) && n > 0)
                    break;
                Console.Write("Dau vao khong lop le. ");
            }

            int m;
            while (true)
            {
                Console.Write("Nhap so cot (m >= 0): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out m) && m > 0)
                    break;
                Console.Write("Dau vao khong lop le. ");
            }

            int[,] matrix = new int[n, m];
            Random rand = new Random(); 


            //In ra danh sách mảng
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    matrix[i,j] = rand.Next(-100, 100);
            

            Console.WriteLine("Danh sach ma tran: ");
            ExportMatrix(n, m, matrix);
            Console.WriteLine();

            //Phần tử lớn nhất / nhỏ nhất
            Console.WriteLine("Phan tu lon nhat: {0}", getMax(n, m, matrix));
            Console.WriteLine("Phan tu nho nhat: {0}", getMin(n, m, matrix));
            Console.WriteLine();

            //Dòng có tổng lớn nhất
            int resSUM = -1000;
            int ans = 0;
            for (int i = 0; i < n; i++)
            {
                int sum = 0;
                for (int j = 0; j < m; j++)
                    sum += matrix[i, j];

                if (resSUM < sum)
                {
                    ans = i;
                    resSUM = sum;
                }
            }
            Console.WriteLine("Dong co tong lon nhat: {0}", ans + 1);
            Console.WriteLine();

            //Tổng các số không phải là số nguyên tố
            int SumNotPrime = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    if (!IsPrime(matrix[i, j])) SumNotPrime += matrix[i, j];

            Console.WriteLine("Tong cac so khong la so nguyen to: {0}", SumNotPrime);
            Console.WriteLine();

            //Xóa dòng thứ k trong ma trận
            int k;
            while (true)
            {
                Console.Write("Nhap dong muon xoa: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out k) && k >= 0)
                    break;
                Console.Write("Dau vao khong lop le. ");
            }

            if (k > n || k <= 0)
                Console.WriteLine("Dong thu {0} khong ton tai", k);
            else
            {
                if (k == n) n--;
                else
                {
                    for (int i = k - 1; i < n - 1; i++)
                        for (int j = 0; j < m; j++)
                            matrix[i, j] = matrix[i + 1, j];
                    n--;
                }
                Console.WriteLine("Da xoa dong thu {0}", k);
            }

            Console.WriteLine("Ma tran sau khi xoa: ");
            ExportMatrix(n, m, matrix);
            Console.WriteLine();

            //Xóa cột chứa phần tử lớn nhất trong ma trận
            int maxTemp = getMax(n, m, matrix);
            while (maxTemp == getMax(n, m, matrix))
            {
                for (int i = getMaxValueCollum(n, m, matrix); i < m - 1; i++)
                    for (int j = 0; j < n; j++)
                        matrix[j, i] = matrix[j, i + 1];
                m--;
            }
            Console.WriteLine("Ma tran sau khi xoa cot chua phan tu lon nhat: ");
            ExportMatrix(n, m, matrix);
        }
    }
}
