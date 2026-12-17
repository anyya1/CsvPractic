using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsvPractic
{
    public static class Class2
    {
        public static void Run()

        {
            if (!File.Exists("table.csv"))
            {
                Console.WriteLine("Файл table.csv не найден.");
                return;
            }

            string[] lines = File.ReadAllLines("table.csv", Encoding.GetEncoding(1251));

            foreach (string line in lines)
            {
                Console.WriteLine(line.Replace(";", " | "));
            }
        }
    }
}