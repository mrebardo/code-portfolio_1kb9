namespace _1KB9_GitDemo
{
    internal class Program
    {   
        static void Main(string[] args)
        {   
            //Задание 1

            Console.WriteLine("=========================================");

            Worker[] workers = { new Manager { Name = "Анна" }, new Developer { Name = "Иван" } };
            
            foreach (var w in workers)
            {
                w.ShowInfo();
                w.Work();
            }

            Console.WriteLine("=========================================");

            //Задание 2

            CookingProcess[] food = {
                new Soup{},
                new Steak{}
            };

            foreach (var f in food)
            {
                f.Preparation();
                f.Cooking();
                f.Done();
                Console.WriteLine();
            }

            Console.WriteLine("=========================================");
        }
    }

    internal abstract class Worker
    {
        public string Name {get; set;} = string.Empty;
        public abstract void Work();

        public void ShowInfo() 
        {
            Console.WriteLine($"Работник: {Name}");
        }
    }

    internal abstract class CookingProcess
    {
        public abstract void Preparation();
        public abstract void Cooking();
        public abstract void Done();
    }
}
