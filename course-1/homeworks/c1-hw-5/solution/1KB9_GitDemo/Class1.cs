namespace _1KB9_GitDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1

            Console.WriteLine("=========================================");

            bool running = true;
            while (running)
            {
                Console.WriteLine("Добро пожаловать в калькулятор 3000000!");
                Console.Write("Введите выражение (или exit): ");
                string input = Console.ReadLine();

                if (input == "exit")
                {
                    Console.WriteLine("ЭЭЭ, куда?!");
                    running = false;
                }
                else
                {
                    string[] parts = input.Split(" ");

                    double nnum1 = double.Parse(parts[0]);
                    string ariff = parts[1];
                    double nnum2 = double.Parse(parts[2]);

                    var calc = new Calc(nnum1, nnum2, ariff);
                    if (ariff == "+")
                    {
                        calc.Add();
                        Console.WriteLine(calc.Otvet);
                    }
                    else if (ariff == "-") {
                        calc.Substract();
                        Console.WriteLine(calc.Otvet);
                    }
                    else if (ariff == "*")
                    {
                        calc.Multiply();
                        Console.WriteLine(calc.Otvet);
                    }
                    else if (ariff == "/")
                    {
                        if (nnum2 == 0)
                        {
                            Console.WriteLine("Нельзя!");
                        }
                        else
                        {
                            calc.Divide();
                            Console.WriteLine(calc.Otvet);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Нету такого действия!");
                    }
                }
            }

            Console.WriteLine("=========================================");

            //Задание 2

            var phone = new Phone { Model = "Samsung Galaxy" };

            phone.Charge(30);
            Console.WriteLine($"Заряд: {phone.Battery}%");

            phone.Use(10);
            Console.WriteLine($"Заряд: {phone.Battery}%");

            Console.WriteLine("=========================================");
        }

        public class Calc
        {
            public double Num1 { get; set; }
            public double Num2 { get; set; }
            public string Arif { get; set; }
            public double Otvet { get; set; }

            public Calc(double num1, double num2, string arif)
            {
                Num1 = num1;
                Num2 = num2;
                Arif = arif;
            }

            public void Add()
            {
                Otvet = Num1 + Num2;
            }

            public void Substract()
            {
                Otvet = Num1 - Num2;
            }

            public void Multiply()
            {
                Otvet = Num1 * Num2;
            }

            public void Divide()
            {
                Otvet = Num1 / Num2;
            }
        }

        public class Phone
        {
            public string Model { get; set; }
            public int Battery { get; set; } = 50;

            public void Charge(int amount)
            {
                Battery += amount;
            }

            public void Use(int amount)
            {
                Battery -= amount;
            }
        }
    }
}