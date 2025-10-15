namespace Bai05
{
    internal class Program
    {
        static string FindDay(int date, int month, int year)
        {
            string[] week = { "Thu 2", "Thu 3", "Thu 4", "Thu 5", "Thu 6", "Thu 7", "Chu nhat"};

            int res = (date + ((153 * (month + 12 * ((14 - month) / 12) - 3) + 2) / 5) +
                      (365 * (year + 4800 - ((14 - month) / 12))) +
                      ((year + 4800 - ((14 - month) / 12)) / 4) -
                      ((year + 4800 - ((14 - month) / 12)) / 100) +
                      ((year + 4800 - ((14 - month) / 12)) / 400) - 32045) % 7;
            return week[res];
        }

        static void Main(string[] args)
        {
            int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            Console.Write("Nhap ngay: ");
            int date = Convert.ToInt32(Console.ReadLine());

            Console.Write("Nhap thang: ");
            int month = Convert.ToInt32(Console.ReadLine());

            Console.Write("Nhap nam: ");
            int year = Convert.ToInt32(Console.ReadLine());

            if (year % 4 == 0 && year % 100 != 0 || year % 400 == 0)
                daysInMonth[1] = 29;

            bool check = true;
            if (month > 12 || month < 1) check = false;
            else if (date < 1 || date > daysInMonth[month - 1]) check = false;

            if (!check) Console.WriteLine("Ngay khong hop le");
            else Console.WriteLine(FindDay(date, month, year));
        }
    }
}
