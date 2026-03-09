
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class UserInterface
{
    private readonly SizeConverter _converter;

    public UserInterface(SizeConverter converter)
    {
        _converter = converter;
    }

    public void Run()
    {
        bool work = true;

        while (work)
        {
            Console.WriteLine("\n=== Система переведення розмірів одягу ===");

            Console.Write("Введіть категорію (наприклад: Shoes): ");
            string category = Console.ReadLine();

            Console.Write("Введіть розмір: ");
            float size = float.Parse(Console.ReadLine());

            Console.Write("Стандарт FROM (EU/US/UK): ");
            string from = Console.ReadLine();

            Console.Write("Стандарт TO (EU/US/UK): ");
            string to = Console.ReadLine();

            try
            {
                float result = _converter.Convert(category, size, from, to);
                ShowResult(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }

            Console.Write("\nБажаєте продовжити? (Y/N): ");
            string answer = Console.ReadLine().Trim().ToUpper();

            if (answer != "Y")
                work = false;
        }

        Console.WriteLine("\nДякуємо за користування програмою!");
    }

    public void ShowResult(float value)
    {
        Console.WriteLine($"Переведений розмір: {value}");
    }
}