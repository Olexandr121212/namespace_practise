namespace namespace_practise
{
    namespace PseudoTextGenerator
    {
        static class Generator
        {
            private static readonly char[] Vowels = { 'a', 'e', 'i', 'o', 'u', 'y' };
            private static readonly char[] Consonants = { 'b', 'c', 'd', 'f', 'g', 'h', 'j', 'k', 'l', 'm', 'n', 'p', 'q', 'r', 's', 't', 'v', 'w', 'x', 'z' };
            private static readonly Random Rand = new Random();

            public static void Start()
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.WriteLine("=== Генератор псевдотексту ===");

                int maxVowels = ReadInteger("Введіть максимальну кількість голосних у слові: ");
                int maxConsonants = ReadInteger("Введіть максимальну кількість приголосних у слові: ");
                int maxWordLength = ReadInteger("Введіть максимальну довжину слова: ");
                int wordCount = ReadInteger("Скільки слів згенерувати? ");

                Console.WriteLine("\n--- Результат генерації ---");

                string resultText = "";
                for (int i = 0; i < wordCount; i++)
                {
                    string word = GeneratePseudoWord(maxVowels, maxConsonants, maxWordLength);
                    resultText += word + " ";
                }

                Console.WriteLine(resultText.Trim());
                Console.WriteLine("\n=============================");
            }

            private static string GeneratePseudoWord(int maxVowels, int maxConsonants, int maxWordLength)
            {
                string word = "";
                int vowelsUsed = 0;
                int consonantsUsed = 0;

                int actualMaxLength = Math.Min(maxWordLength, maxVowels + maxConsonants);

                while (word.Length < actualMaxLength)
                {
                    bool chooseVowel = Rand.Next(0, 2) == 0;

                    if (chooseVowel && vowelsUsed < maxVowels)
                    {
                        word += Vowels[Rand.Next(Vowels.Length)];
                        vowelsUsed++;
                    }
                    else if (!chooseVowel && consonantsUsed < maxConsonants)
                    {
                        word += Consonants[Rand.Next(Consonants.Length)];
                        consonantsUsed++;
                    }
                    else if (vowelsUsed < maxVowels)
                    {
                        word += Vowels[Rand.Next(Vowels.Length)];
                        vowelsUsed++;
                    }
                    else if (consonantsUsed < maxConsonants)
                    {
                        word += Consonants[Rand.Next(Consonants.Length)];
                        consonantsUsed++;
                    }
                    else
                        break;
                }

                return word;
            }

            private static int ReadInteger(string message)
            {
                int result;
                while (true)
                {
                    Console.Write(message);
                    if (int.TryParse(Console.ReadLine(), out result) && result > 0)
                        return result;
                    Console.WriteLine("Введіть число більше за 0!");
                }
            }
        }
    }
}

