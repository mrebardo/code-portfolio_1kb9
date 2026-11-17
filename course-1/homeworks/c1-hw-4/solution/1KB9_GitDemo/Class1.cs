namespace _1KB9_GitDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1

            Console.WriteLine("=========================================");

            int[] grades = {5, 4, 4, 5, 2, 3, 4};

            int sum = 0;
            int five = 0;
            int two = 0;
            double avg = 0;

            for (int i = 0; i < grades.Length; i++)
            {
                sum = sum + grades[i];
                
                avg = (double)sum/7;
            }

            for (int i = 0; i < grades.Length; i++)
            {
                if (grades[i] == 5)
                {
                    five++;
                }
            }

            for (int i = 0; i < grades.Length; i++)
            {
                if (grades[i] == 2)
                {
                    two++;
                }
            }

            Console.WriteLine($"Среднее значение - {avg}");
            Console.WriteLine($"Количество пятерок на неделе - {five}");
            Console.WriteLine($"Количество двоек на неделе - {two}");

            Console.WriteLine("=========================================");

            //Задание 2

            int[] massiv = {1, 2, 3, 4, 5};

            for (int i = 0; i < massiv.Length; i++)
            {
                Console.WriteLine(massiv[i]);
            }

            for (int i = 4; i >= 0; i--)
            {
                Console.WriteLine(massiv[i]);
            }

            Console.WriteLine("=========================================");

            //Задание 3

            int[] digits = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20};

            foreach (int digit in digits)
            {
                if (digit % 2 != 0)
                {
                    continue;
                } else
                {
                    Console.WriteLine(digit);
                }
            }

            Console.WriteLine("=========================================");

            //Задание 4

            while (true)
            {
                Console.Write("Введите пароль: ");
                string password = Console.ReadLine();

                if (password == "1234")
                {
                    Console.WriteLine("Вы успешно вошли!");
                    break;
                } else
                {
                    Console.WriteLine("Неверный пароль!");
                }
            }

            Console.WriteLine("=========================================");
        }
    }
}
