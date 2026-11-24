namespace _1KB9_GitDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var car = new Car("Audi", 50);
            Console.WriteLine($"{car.Brand} едет со скоростью {car.Speed} км/ч");
        }

        public class Car
        {
            public string Brand { get; set; }
            public double Speed { get; set; }

            public Car(string brand, double speed)
            {
                Brand = brand;
                Speed = speed;
            }

            public void Accelerate()
            {
                Speed += 10;
            }
        }
    }
}