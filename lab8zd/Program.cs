using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        bool running = true;

        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowAbout(); Pause(); break;
                case "2": ShowCostTable(); Pause(); break;
                case "3": ShowWorkloadTable(); Pause(); break;
                case "0": running = false; break;
                default:
                    Console.WriteLine("Немає такого пункту.");
                    Pause();
                    break;
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("=== Книжка в бібліотеці ===");
        Console.WriteLine("1 — Про програму");
        Console.WriteLine("2 — Таблиця вартості книги");
        Console.WriteLine("3 — Таблиця надходження книг");
        Console.WriteLine("0 — Вихід");
        Console.Write("Ваш вибір: ");
    }

    static void ShowAbout()
    {
        Console.WriteLine("Тема: Книжка в бібліотеці");
        Console.WriteLine("Сутність: книга");
        Console.WriteLine("Назва — string");
        Console.WriteLine("Автор — string");
        Console.WriteLine("Рік видання — int");
        Console.WriteLine("Жанр — string");
        Console.WriteLine("Кількість сторінок — int");
        Console.WriteLine("Кількість примірників — int");
    }

    static double CalculateCost(double pages, double price)
    {
        return pages * price;
    }

    static void ShowCostTable()
    {
        double start = ReadDouble("Початок: ", 1, 1000);
        double end = ReadDouble("Кінець: ", start, 2000);
        double step = ReadDouble("Крок: ", 0.1, 1000);

        PrintTable(start, end, step);
    }

    static void PrintTable(double start, double end, double step)
    {
        Console.WriteLine("\nСторінки\tВартість");

        for (double pages = start; pages <= end; pages += step)
        {
            double cost = CalculateCost(pages, 0.8) + 20;
            Console.WriteLine($"{pages:F1}\t\t{cost:F2} грн");
        }
    }

    static void ShowWorkloadTable()
    {
        int rows = ReadInt("Кількість жанрів: ", 1, 10);
        int cols = ReadInt("Кількість місяців: ", 1, 10);

        int[,] data = new int[10, 10];
        int[] totals = new int[10];
        int grandTotal = 0;

        Console.Write("Жанр");

        for (int c = 0; c < cols; c++)
            Console.Write($"\tМісяць {c + 1}");

        Console.WriteLine("\tРазом");

        for (int r = 0; r < rows; r++)
        {
            int rowTotal = 0;
            Console.Write($"Жанр {r + 1}");

            for (int c = 0; c < cols; c++)
            {
                data[r, c] = (r + 1) * 2 + (c + 1);
                rowTotal += data[r, c];
                totals[c] += data[r, c];

                Console.Write($"\t{data[r, c]}");
            }

            grandTotal += rowTotal;
            Console.WriteLine($"\t{rowTotal}");
        }

        Console.Write("Разом");

        for (int c = 0; c < cols; c++)
            Console.Write($"\t{totals[c]}");

        Console.WriteLine($"\t{grandTotal}");
    }

    static double ReadDouble(string prompt, double min, double max)
    {
        double number;

        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out number)
                && number >= min && number <= max)
                return number;

            Console.WriteLine($"Введіть число від {min} до {max}.");
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        int number;

        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out number)
                && number >= min && number <= max)
                return number;

            Console.WriteLine($"Введіть ціле число від {min} до {max}.");
        }
    }

    static void Pause()
    {
        Console.WriteLine("\nНатисніть будь-яку клавішу...");
        Console.ReadKey();
        Console.Clear();
    }
}