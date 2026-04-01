using OOP_LB03._5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LB03_5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Money myWallet = new Money(4);
            Console.WriteLine("=== Лабораторна робота №3.5 ===");

            // Початкове заповнення
            myWallet[0] = new BillStack(Nominal.FIVE_HUNDRED, 5);
            myWallet[1] = new BillStack(Nominal.TEN, 10);
            myWallet[2] = new BillStack(Nominal.TWO, 50);
            myWallet[3] = new BillStack(Nominal.ONE_THOUSAND, 2);

            Console.WriteLine("\n--- Початковий стан ---");
            myWallet.Display();
            Console.WriteLine($"Загальна сума: {myWallet.GetSum()} грн.");

            // Ввід з клавіатури
            Console.WriteLine("\n--- Оновлення даних (метод Read) ---");
            myWallet.Read();

            // Сортування (вимога варіанту 13)
            myWallet.SortByNominal();
            Console.WriteLine("\n--- Після редагування та сортування ---");
            myWallet.Display();
            Console.WriteLine($"Нова сума: {myWallet.GetSum()} грн.");

            // Робота з операторами
            Console.WriteLine("\n--- Тестування операторів ---");
            Money secondWallet = new Money(myWallet); // Копія

            // Додавання (оператор +)
            Money doubleWallet = myWallet + secondWallet;
            Console.WriteLine("Сума двох однакових гаманців (оператор +):");
            Console.WriteLine($"Загальна сума doubleWallet: {doubleWallet.GetSum()} грн.");

            // Порівняння (оператор ==)
            if (myWallet == secondWallet)
            {
                Console.WriteLine("Результат порівняння: Гаманці мають однакову суму.");
            }

            Console.WriteLine("\nРоботу завершено. Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}