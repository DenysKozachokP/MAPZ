using System;

public class ConversionManager
{
    private MemoryConverter converter;
    private UserInterface ui;

    public ConversionManager()
    {
        converter = new MemoryConverter();
        ui = new UserInterface();
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            ui.ShowMenu();

            int choice;
            bool ok = int.TryParse(Console.ReadLine(), out choice);
            if (!ok)
            {
                Console.WriteLine("Помилка: введіть число!");
                continue;
            }

            double value = ui.GetValue();
            double result = Process(choice, value);

            ui.ShowResult(result);

            running = ui.AskContinue();
        }
    }

    private double Process(int choice, double value)
    {
        switch (choice)
        {
            case 1: return converter.BytesToBits(value);
            case 2: return converter.BytesToKB(value);
            case 3: return converter.BytesToMB(value);
            case 4: return converter.BytesToGB(value);
            case 5: return converter.BitsToBytes(value);
            case 6: return converter.KBToBytes(value);
            case 7: return converter.MBToBytes(value);
            case 8: return converter.GBToBytes(value);
            default:
                Console.WriteLine("Невірний вибір!");
                return 0;
        }
    }
}
