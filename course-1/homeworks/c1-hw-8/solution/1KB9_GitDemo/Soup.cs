namespace _1KB9_GitDemo
{
    internal class Soup : CookingProcess
    {
        public override void Preparation()
        {
            Console.WriteLine("1. Чистим и нарезаем картофель кубиками.");
            Console.WriteLine("2. Шинкуем капусту и натираем морковь со свеклой.");
            Console.WriteLine("3. Ставим кастрюлю с водой на плиту.");
        }

        public override void Cooking()
        {
            Console.WriteLine("Варим суп на медленном огне...");
        }

        public override void Done()
        {
            Console.WriteLine("Суп готов, с вас 9029283 рублей");
        }
    }
}
