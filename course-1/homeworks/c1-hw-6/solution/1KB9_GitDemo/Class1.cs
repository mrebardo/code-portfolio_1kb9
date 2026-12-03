namespace _1KB9_GitDemo
{
    internal class Program
    {   
        static void Main(string[] args)
        {
            //Задание 1

            Console.WriteLine("=========================================");

            var m1 = new Movie();
            var m2 = new Movie("Матрица");
            var m3 = new Movie("Начало", "Фантастика", 9);

            m1.PrintInfo();
            m2.PrintInfo();
            m3.PrintInfo();

            Console.WriteLine("=========================================");
            
            //Задание 2

            var kettle = new Kettle();
            kettle.Name = "Redmond";
            kettle.TurnOn();
            kettle.Boil();

            var toaster = new Toaster();
            toaster.Name = "Philips";
            toaster.TurnOn();
            toaster.Toast();

            var k = new Kettle();
            var t = new Toaster();

            k.Beep();
            t.Beep();

            Console.WriteLine("=========================================");
        }

        public class Movie
        {
            public string Title { get; set; } = string.Empty;
            public string Genre { get; set; } =  string.Empty;
            public double Rating { 
                get;
                set
                {
                    if (value < 0 || value > 10)
                    {
                        field = 0;
                    }
                    else
                    {
                        field = value;
                    }
                }
            }

            public Movie(string title, string genre, double rating)
            {
                Title = title;
                Genre = genre;
                Rating = rating;
            }
            
            public Movie() : this("Без названия", "Неизвестен", 0)
            {
            }

            public Movie(string title) : this(title, "Неизвестен", 0) 
            {
            }

            public void PrintInfo()
            {
                Console.WriteLine($"Название: {Title}, жанр: {Genre}, рейтинг: {Rating}");
            }
        }

        public class Device
        {
            public string Name { get; set; } = string.Empty;

            public void TurnOn()
            {
                Console.WriteLine("Устройство включено.");
            }

            public virtual void Beep()
            {
                Console.WriteLine("Устройство подаёт сигнал.");
            }
        }

        public class Kettle : Device
        {

            public void Boil()
            {
                Console.WriteLine($"{Name} кипятит воду.");
            }

            public override void Beep()
            {
                Console.WriteLine("Чайник пикнул: пи-пи!");
            }
        }

        public class Toaster : Device
        {

            public void Toast()
            {
                Console.WriteLine($"{Name} поджаривает хлеб.");
            }

            public override void Beep()
            {
                Console.WriteLine("Тостер пикнул: динь!");
            }
        }
    }
}