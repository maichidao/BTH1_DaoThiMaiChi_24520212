namespace Bai03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};

            Console.Write("Nhap ngay: ");
            int date = Convert.ToInt32(Console.ReadLine());

            Console.Write("Nhap thang: ");
            int month = Convert.ToInt32(Console.ReadLine());

            Console.Write("Nhap nam: ");
            int year = Convert.ToInt32(Console.ReadLine());

            if (year % 4 == 0 && year % 100 != 0 || year % 400 == 0)
            {
                daysInMonth[1] = 29;
            }

            bool check = true;
            if (month > 12 || month < 1) check = false;
            else if (date < 1 || date > daysInMonth[month-1]) check = false;

            if (check) Console.WriteLine("Ngay hop le");
            else Console.WriteLine("Ngay khong hop le");

        }
    }
}
