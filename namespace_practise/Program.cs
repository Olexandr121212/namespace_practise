namespace namespace_practise
{
    using storageModelling;
    using System.Text;

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // ==================================
            // |             TASK 1             |
            // ==================================
            //Console.WriteLine($"Random Even Number: {NumGenerator.EvenNumberGenerator.getRandomEvenNumber(1, 100)}");
            //Console.WriteLine($"Random Odd Number: {NumGenerator.OddNumberGenerator.getRandomOddNumber(1, 100)}");
            //Console.WriteLine($"Random Prime Number: {NumGenerator.PrimeNumberGenerator.getRandomPrimeNumber(1, 100)}");
            //Console.WriteLine($"Random Fibonacci Number: {NumGenerator.FibonacciNumberGenerator.getRandomFibonacciNumber(1, 100)}");

            // ==================================
            // |             TASK 2             |
            // ==================================
            //ShapePrinter.Triangle.PrintTriangle(5);
            //Console.WriteLine();
            //ShapePrinter.Rectangle.PrintRectangle(5, 3);
            //Console.WriteLine();
            //ShapePrinter.Square.PrintSquare(5);

            // ==================================
            // |             TASK 3             |
            // ==================================
            //GuessNumGame.Game.StartGame();

            // ==================================
            // |             TASK 4             |
            // ==================================
            //PseudoTextGenerator.Generator.Start();

            // ==================================
            // |             TASK 5             |
            // ==================================
            //Modelling storage = new Modelling();
            //while (true)
            //{
            //    Console.WriteLine("===== Меню =====\n" +
            //        "1. Показати товари\n" +
            //        "2. Додати товар\n" +
            //        "3. Видалити товар\n" +
            //        "4. Змінити товар\n" +
            //        "0. Вихід\n" +
            //        "> ");
            //    int.TryParse(Console.ReadLine(), out int choice);

            //    switch (choice)
            //    {
            //        case 0:
            //            return;
            //        case 1:
            //            storage.showItems();
            //            break;
            //        case 2:
            //            storage.addItem();
            //            break;
            //        case 3:
            //            storage.deleteItem();
            //            break;
            //        case 4:
            //            storage.modifyItem();
            //            break;
            //        default:
            //            Console.WriteLine("Невідома опція!");
            //            break;
            //    }
            //}

            // ==================================
            // |             TASK 6             |
            // ==================================
            //Employee[] employees =
            //{
            //    new Employee("Матвій", 20, 40000),
            //    new Employee("Ілля", null, 25000),
            //    new Employee("Петро", 40, null),
            //    new Employee("Коля", null, null)
            //};

            //foreach (Employee employee in employees)
            //{
            //    employee.showInfo();
            //    Console.WriteLine("=================");
            //}
        }
    }
}
