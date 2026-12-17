using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsvPractic
{
    public static class Class3
    {
        public static void Run()
        {
            Console.Write("Исходный файл: ");
            string src = Console.ReadLine();

            Console.Write("Кодировка (например, utf-8, utf-16, windows-1251): ");
            string encName = Console.ReadLine();

            Console.Write("Новый разделитель: ");
            string sep = Console.ReadLine();

            Console.Write("Новый файл: ");
            string dst = Console.ReadLine();

            if (!File.Exists(src))
            {
                Console.WriteLine("Файл не найден.");
                return;
            }

            Encoding enc;
            try { enc = Encoding.GetEncoding(encName); }
            catch { enc = Encoding.UTF8; Console.WriteLine("Кодировка не распознана, использую UTF-8."); }

            string[] lines = File.ReadAllLines(src);

            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = lines[i].Replace(";", sep);
            }

            File.WriteAllLines(dst, lines, enc);

            Console.WriteLine("Готово! Новый файл: " + dst);
        }
    }
}