namespace namespace_practise
{
    namespace NumGenerator
    {
        static internal class EvenNumberGenerator
        {
            static public int getRandomEvenNumber(int min, int max)
            {
                Random random = new Random();
                int randomNumber = random.Next(min, max + 1);
                if (randomNumber % 2 != 0)
                {
                    randomNumber++;
                    if (randomNumber > max)
                        randomNumber -= 2;
                }
                return randomNumber;
            }
        }

        static internal class OddNumberGenerator
        {
            static public int getRandomOddNumber(int min, int max)
            {
                Random random = new Random();
                int randomNumber = random.Next(min, max + 1);
                if (randomNumber % 2 == 0)
                {
                    randomNumber++;
                    if (randomNumber > max)
                        randomNumber -= 2;
                }
                return randomNumber;
            }
        }

        static internal class PrimeNumberGenerator
        {
            static public int getRandomPrimeNumber(int min, int max)
            {
                Random random = new Random();
                int randomNumber;
                do
                {
                    randomNumber = random.Next(min, max + 1);
                } while (!isPrime(randomNumber));
                return randomNumber;
            }
            static private bool isPrime(int number)
            {
                if (number <= 1) return false;
                for (int i = 2; i <= Math.Sqrt(number); i++)
                    if (number % i == 0) return false;
                return true;
            }
        }

        static internal class FibonacciNumberGenerator
        {
            static public int getRandomFibonacciNumber(int min, int max)
            {
                Random random = new Random();
                int randomNumber;
                do
                {
                    randomNumber = random.Next(min, max + 1);
                } while (!isFibonacci(randomNumber));
                return randomNumber;
            }
            static private bool isFibonacci(int number)
            {
                if (number < 0) return false;
                int a = 0, b = 1;
                while (b < number)
                {
                    int temp = b;
                    b += a;
                    a = temp;
                }
                return b == number || number == 0;
            }
        }
    }
}