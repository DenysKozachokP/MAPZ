using System;

public class UserInterface
{
    public void ShowMenu()
    {
        Console.WriteLine("\n===== Memory Converter =====");
        Console.WriteLine("1. Bytes -- Bits");
        Console.WriteLine("2. Bytes -- KB");
        Console.WriteLine("3. Bytes -- MB");
        Console.WriteLine("4. Bytes -- GB");
        Console.WriteLine("5. Bits -- Bytes");
        Console.WriteLine("6. KB -- Bytes");
        Console.WriteLine("7. MB -- Bytes");
        Console.WriteLine("8. GB -- Bytes");
        Console.Write("Виберіть варіант: ");
    }

    public double GetValue()
    {
        Console.Write("Введіть значення: ");
        return Convert.ToDouble(Console.ReadLine());
    }

    public void ShowResult(double r)
    {
        Console.WriteLine($"Результат: {r}");
    }

    public bool AskContinue()
    {
        Console.Write("\nПродовжити? (y/n): ");
        string ans = Console.ReadLine().ToLower();
        return ans == "y" || ans == "yes" || ans == "д";
    }
}
