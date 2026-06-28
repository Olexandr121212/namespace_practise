namespace namespace_practise
{
    namespace GuessNumGame
    {
        static internal class Game
        {
            static public void StartGame()
            {
                Console.WriteLine("Загадайте число від 1 до 100, а я спробую його вгадати.");

                Random random = new Random();
                int min = 1;
                int max = 100;

                while (true)
                {
                    int guess = random.Next(min, max + 1);
                    Console.WriteLine($"Я думаю, що ваше число: {guess}.\nВведіть 1 - більше, 2 - менше, 3 - так:");
                    string? userChoice = Console.ReadLine();

                    switch (userChoice)
                    {
                        case "1":
                            if (guess == 100) 
                            {
                                Console.WriteLine("Помилка, число 100 - максимальне значення");
                                return;
                            }
                            min = guess + 1;
                            break;
                        case "2":
                            if (guess == 1) 
                            {
                                Console.WriteLine("Помилка, число 1 - мінімальне значення");
                                return;
                            }
                            max = guess - 1;
                            break;
                        case "3":
                            Console.WriteLine("Урааааа...");
                            return;
                        default:
                            Console.WriteLine("Помилка");
                            return;
                    }
                }
            }
        }
    }
}