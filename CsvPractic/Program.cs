using System;
using System.Text;

namespace CsvPractic
{
    class Program
    {
        static void Main(string[] args)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            Console.WriteLine("1 - Запись контактов");
            Console.WriteLine("2 - Вывод таблицы");
            Console.WriteLine("3 - Смена разделителя и кодировки");
            Console.Write("Выбор: ");

            string choice = Console.ReadLine();

            if (choice == "1") Class1.Run();
            else if (choice == "2") Class2.Run();
            else if (choice == "3") Class3.Run();
            else Console.WriteLine("Неверный выбор.");
        }
    }
}
