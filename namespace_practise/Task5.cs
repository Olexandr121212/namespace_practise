using System.Text;
using static System.Console;

namespace namespace_practise
{
    namespace storageModelling
    {
        class Modelling
        {
            private List<Item> items;

            public Modelling()
            {
                items = new List<Item>();
            }

            private int findItem(string name)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].getName().Equals(name, StringComparison.OrdinalIgnoreCase))
                        return i;
                }
                return -1;
            }

            public void addItem()
            {
                Write("Введіть назву товару: ");
                string? name = ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                {
                    WriteLine("Назва не може бути порожньою!");
                    return;
                }

                Write("Введіть к-сть: ");
                int.TryParse(ReadLine(), out int number);

                Write("Введіть ціну: ");
                int.TryParse(ReadLine(), out int price);

                Write("Виберіть категорію (1 - Електроніка, 2 - Меблі, 3 - Їжа): ");
                Category category = int.TryParse(Console.ReadLine(), out int categoryInt) && Enum.IsDefined(typeof(Category), categoryInt)
                    ? (Category)categoryInt
                    : (Category)0;

                int index = findItem(name);
                if (index != -1)
                {
                    items[index].setNumber(items[index].getNumber() + number);
                    WriteLine("Кількість товару успішно оновлено!");
                }
                else
                {
                    items.Add(new Item(name, number, price, category));
                    WriteLine("Успішно додано!");
                }
            }

            public void deleteItem()
            {
                Write("Введіть назву товару: ");
                string? name = ReadLine();
                if(string.IsNullOrWhiteSpace(name))
                {
                    WriteLine("Назва не може бути порожньою!");
                    return;
                }

                int index = findItem(name);
                if (index == -1)
                {
                    WriteLine("Товар із такою назвою не знайдено!");
                    return;
                }

                Write("Введіть к-сть: ");
                int.TryParse(ReadLine(), out int number);
                if(number<1)
                {
                    WriteLine("К-сть має бути більшою за 0!");
                    return;
                }

                if (number == items[index].getNumber())
                    items.RemoveAt(index);
                else if (number > items[index].getNumber())
                {
                    WriteLine("Недостатньо товару на складі!");
                    return;
                }
                else
                    items[index].setNumber(items[index].getNumber() - number);

                WriteLine("Успішно видалено!");
            }

            public void modifyItem()
            {
                Write("Введіть назву товару: ");
                string? name = ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                {
                    WriteLine("Назва не може бути порожньою!");
                    return;
                }

                int index = findItem(name);
                if (index == -1)
                {
                    WriteLine("Товар не знайдено!");
                    return;
                }

                Write("Що змінити?\n" +
                    "1. Назву\n" +
                    "2. К-сть\n" +
                    "3. Ціну\n" +
                    "4. Категорію\n" +
                    "> ");
                int.TryParse(ReadLine(), out int choice);

                switch (choice)
                {
                    case 1:
                        Write("Введіть нову назву: ");
                        string? newName = ReadLine();
                        if(string.IsNullOrWhiteSpace(newName))
                        {
                            WriteLine("Назва не може бути пустою!");
                            return;
                        }
                        items[index].setName(newName);
                        break;

                    case 2:
                        Write("Введіть нову к-сть: ");
                        int.TryParse(ReadLine(), out int newNumber);
                        if (newNumber < 1)
                        {
                            WriteLine("К-сть має бути додатньою!");
                            return;
                        }
                        items[index].setNumber(newNumber);
                        break;

                    case 3:
                        Write("Введіть нову ціну: ");
                        int.TryParse(ReadLine(), out int newPrice);
                        if (newPrice < 0)
                        {
                            WriteLine("Ціна не може бути від'ємною!");
                            return;
                        }
                        items[index].setPrice(newPrice);
                        break;

                    case 4:
                        Write("Виберіть категорію (1 - Електроніка, 2 - Меблі, 3 - Їжа");
                        Category newCategory = int.TryParse(Console.ReadLine(), out int categoryInt) && Enum.IsDefined(typeof(Category), categoryInt)
                            ? (Category)categoryInt
                            : (Category)0;
                        items[index].setCategory(newCategory);
                        break;

                    default:
                        WriteLine("Невідома опція!");
                        return;
                }
                WriteLine("Успішно змінено!");
            }

            public void showItems()
            {
                if (items.Count == 0)
                {
                    WriteLine("Склад порожній.");
                    return;
                }

                foreach (Item item in items)
                {
                    WriteLine($"=================================\n" +
                        $"Назва: {item.getName()}\n" +
                        $"К-сть: {item.getNumber()}\n" +
                        $"Ціна: {item.getPrice()}\n" +
                        $"Категорія: {item.getCategory()}\n");
                }
                WriteLine($"=================================");
            }
        }
    }
}
