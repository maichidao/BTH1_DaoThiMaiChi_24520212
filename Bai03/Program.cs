namespace Bai03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};

            int date;
            while (true)
            {
                Console.Write("Nhap ngay: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out date))
                    break;
                Console.Write("Dau vao khong lop le. ");
            }

            int month;
            while (true)
            {
                Console.Write("Nhap thang: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out month))
                    break;
                Console.Write("Dau vao khong lop le. ");
            }

            int year;
            while (true)
            {
                Console.Write("Nhap nam: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out year))
                    break;
                Console.Write("Dau vao khong lop le. ");
            }

            bool check = true;
            if (year < 1) check = false;
            else if (month > 12 || month < 1) check = false;
            else if (date < 1 || date > daysInMonth[month-1]) check = false;

            if (check) Console.WriteLine("Ngay hop le");
            else Console.WriteLine("Ngay khong hop le");

        }
    }
}
