namespace Bai04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            int month;
            while (true)
            {
                Console.Write("Nhap thang: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out month) && month > 0 && month < 13)
                    break;
                Console.Write("Dau vao khong lop le. ");
            }

            int year;
            while (true)
            {
                Console.Write("Nhap nam: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out year) && year > 0)
                    break;
                Console.Write("Dau vao khong lop le. ");
            }

            if (year % 4 == 0 && year % 100 != 0 || year % 400 == 0)
            {
                daysInMonth[1] = 29;
            }

            Console.WriteLine(daysInMonth[month-1]);
        }
    }
}
