using System;
using System.Collections.Generic;

namespace Spisok_produktov
{
    internal class Program
    {
        static List<Product> products = new List<Product>();

        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать в программу «Список покупок»!");

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1. Добавить товар");
                Console.WriteLine("2. Показать список");
                Console.WriteLine("3. Удалить товар");
                Console.WriteLine("4. Посчитать общую сумму");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        AddProduct();
                        break;
                    case "2":
                        ShowProducts();
                        break;
                    case "3":
                        RemoveProduct();
                        break;
                    case "4":
                        ShowTotal();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Нет такого пункта.");
                        break;
                }
            }
        }

        static void AddProduct()
        {
            string name = ReadName();
            decimal price = ReadPrice();
            int quantity = ReadQuantity();

            products.Add(new Product(name, price, quantity));
            Console.WriteLine($"Товар {name} добавлен.");
        }

        static string ReadName()
        {
            while (true)
            {
                Console.Write("Название: ");
                string name = (Console.ReadLine() ?? "").Trim();

                if (name != "")
                    return name;

                Console.WriteLine("Название не может быть пустым.");
            }
        }

        static decimal ReadPrice()
        {
            while (true)
            {
                Console.Write("Цена: ");

                if (decimal.TryParse(Console.ReadLine(), out decimal price) && price > 0)
                    return price;

                Console.WriteLine("Введите число больше нуля.");
            }
        }

        static int ReadQuantity()
        {
            while (true)
            {
                Console.Write("Количество: ");

                if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
                    return quantity;

                Console.WriteLine("Введите целое число больше нуля.");
            }
        }

        static void ShowProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            for (int i = 0; i < products.Count; i++)
            {
                Product p = products[i];
                Console.WriteLine($"{i + 1}. {p.Name} | {p.Price:F2} x {p.Quantity} = {p.Total:F2}");
            }
        }

        static void RemoveProduct()
        {
            ShowProducts();

            if (products.Count == 0)
                return;

            Console.Write("Номер товара для удаления: ");

            if (!int.TryParse(Console.ReadLine(), out int number) || number < 1 || number > products.Count)
            {
                Console.WriteLine("Неверный номер.");
                return;
            }

            
            string name = products[number - 1].Name;
            products.RemoveAt(number - 1);

            Console.WriteLine($"Товар {name} удален.");
        }

        static void ShowTotal()
        {
            decimal sum = 0;

            foreach (Product p in products)
                sum += p.Total;

            Console.WriteLine($"Общая сумма: {sum:F2}");
        }
    }
}