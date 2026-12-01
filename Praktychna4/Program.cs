using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Симуляція магазину");
            Console.WriteLine("2. Соціальна мережа");
            Console.WriteLine("0. Вихід");

            int choice = Input.ReadInt("Оберіть завдання: ", 0, 2);

            if (choice == 1)
            {
                ShopSimulation.Run();
            }
            else if (choice == 2)
            {
                SocialNetwork network = new SocialNetwork();
                network.Run();
            }
            else
            {
                return;
            }
        }
    }
}

static class Input
{
    public static int ReadInt(string message, int min, int max)
    {
        while (true)
        {
            Console.Write(message);
            string line = Console.ReadLine();

            if (int.TryParse(line, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine("Введіть число від " + min + " до " + max);
        }
    }

    public static string ReadText(string message)
    {
        while (true)
        {
            Console.Write(message);
            string line = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(line))
            {
                return line.Trim();
            }

            Console.WriteLine("Текст не може бути порожнім");
        }
    }
}