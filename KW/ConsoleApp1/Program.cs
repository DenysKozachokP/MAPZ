using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            var table = new SizeTable("Shoes");

            table.Sizes.Add("EU", new List<float> { 39, 40, 41, 42, 43 });
            table.Sizes.Add("US", new List<float> { 7, 8, 9, 10, 11 });
            table.Sizes.Add("UK", new List<float> { 6, 7, 8, 9, 10 });

            SizeConverter converter = new SizeConverter(table);
            UserInterface ui = new UserInterface(converter);

            ui.Run();

            Console.ReadKey();
        }
    }
}
