namespace _1KB9_GitDemo
{
    internal class Steak : CookingProcess
    {
        public override void Preparation()
        {
            Console.WriteLine("1. Достаем мясо из холодильника заранее, чтобы оно нагрелось до комнатной температуры.");
            Console.WriteLine("2. Промакиваем стейк бумажным полотенцем, солим и перчим.");
            Console.WriteLine("3. Сильно разогреваем сковороду с маслом.");
        }

        public override void Cooking()
        {
            Console.WriteLine("Обжариваем стейк по 2-3 минуты с каждой стороны, добавив сливочное масло, чеснок и розмарин.");
        }

        public override void Done()
        {
            Console.WriteLine("Стейк готов, прожарка well well well done x999, кто будет есть?");
        }
    }
}
