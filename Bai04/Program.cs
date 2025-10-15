namespace Bai04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            Console.Write("Nhap thang: ");
            int month = Convert.ToInt32(Console.ReadLine());

            Console.Write("Nhap nam: ");
            int year = Convert.ToInt32(Console.ReadLine());

            if (year % 4 == 0 && year % 100 != 0 || year % 400 == 0)
            {
                daysInMonth[1] = 29;
            }

            Console.WriteLine(daysInMonth[month-1]);
        }
    }
}
