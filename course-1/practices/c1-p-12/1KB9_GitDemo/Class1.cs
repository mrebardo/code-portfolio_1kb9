namespace _1KB9_GitDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var kettle = new Kettle("Чайник");
            var toaster = new Toaster("Тостер");

            kettle.Boil();
            toaster.Toast();   
        }

        public class Device
        {
            public string Name { get; set; } = string.Empty;

            public Device(string name)
            {
                Name = name;
            }
            public void TurnOn()
            {
                Console.WriteLine("Устройство включено.");
            }

            public virtual void Beep()
            {
                Console.WriteLine("Устройство подает сигнал.");
            }
        }

        public class Kettle : Device
        {
            public Kettle(string name) : base(name)
            {
            }

            public void Boil()
            {
                Console.WriteLine($"{Name} кипятит воду.");
            }

            public override void Beep()
            {
                Console.WriteLine($"{Name} пикнул: пи-пи!");
            }
        }

        public class Toaster : Device
        {
            public Toaster(string name) : base(name)
            {
            }

            public void Toast()
            {
                Console.WriteLine($"{Name} поджаривает хлеб.");
            }

            public override void Beep()
            {
                Console.WriteLine($"{Name} пикнул: динь!");
            }   
        }
    }
}