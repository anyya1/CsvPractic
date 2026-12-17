using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsvPractic
{
    public static class Class1
    {
        public static void Run()
        {
            Console.Write("Количество контактов: ");
            int n = int.Parse(Console.ReadLine());

            using (StreamWriter w = new StreamWriter("contacts.csv", false, System.Text.Encoding.UTF8))
            {
                w.WriteLine("name;contact");

                for (int i = 0; i < n; i++)
                {
                    Console.Write("Название: ");
                    string name = Console.ReadLine();

                    Console.Write("Контакт: ");
                    string contact = Console.ReadLine();

                    w.WriteLine(name + ";" + contact);
                }
            }

            Console.WriteLine("Готово! Файл contacts.csv создан.");
        }
    }
}