using System.Globalization;

namespace _1KB9_GitDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1

            int[] nums = new int[4];

            nums[0] = 1;
            nums[1] = 2;
            nums[2] = 3;
            nums[3] = 4;

            for (int i = 0; i < nums.Length; i++)
            {
                Console.WriteLine(nums[i]);
            }

            //Задание 2

            int[] grades = {1, 2, 3, 4, 5};

            int sum = 0;

            foreach (int grade in grades)
            {
                sum = sum + grade;
            }
            
            Console.WriteLine(sum);

            //Задание 3

            int[] max_list = {1, 2, 3, 4, 5, 6, 7, 8};

            int max = 0;

            for (int i = 0; i < max_list.Length; i++)
            {
                if (max_list[i] > max)
                {
                    max = max_list[i];
                }
            }

            Console.WriteLine(max);

            //Задание 4

            string[] fruits = {"apple", "banana", "grape", "orange", "lemon"};

            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            //Задание 5
            
            int[,] matrix =
            {
                {1, 2, 3},
                {4, 5, 6}
            };

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"{matrix[i, j]} ");
                }
                Console.WriteLine();
            }

            //Задание 6

            bool correct = false;

            do
            {
                Console.Write("Введите пароль (нужен именно 1234): ");
                string password = Console.ReadLine();

                if (password == "1234")
                {
                    correct = true;
                    Console.WriteLine("Молодец");
                }
            } while (!correct);
        }
    }
}
