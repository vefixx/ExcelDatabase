using System;
using System.Globalization;
using System.Linq;
using СSharp_Lab5.Contexts;
using СSharp_Lab5.Entities;
using СSharp_Lab5.Enums;

namespace СSharp_Lab5;

class Program
{
    private static ExcelWorkbookContext _context;

    static void Main(string[] args)
    {
        _context = new ExcelWorkbookContext(@"C:\Users\vefixx\OneDrive\Рабочий стол\LR5-var2.xlsx");

        _context.LoadDatabase();

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("1. Добавить строку в таблицу");
            Console.WriteLine("2. Удалить строку из таблицы");
            Console.WriteLine("3. Запрос к одной таблице");
            Console.WriteLine("4. Запрос к двум таблицам");
            Console.WriteLine("5. Запрос к трём таблицам");
            Console.WriteLine("0. Выход");
            Console.Write("Введите номер: ");

            string choice = Console.ReadLine();

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    Task1();
                    break;

                case "2":
                    Task2();
                    break;

                case "3":
                    Task3();
                    break;

                case "4":
                    Task4();
                    break;

                case "5":
                    Task5();
                    break;

                case "0":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Неверный ввод.");
                    break;
            }
        }
    }

    static int ReadInt(string message)
    {
        int result;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out result))
                return result;

            Console.WriteLine("Введите целое число");
        }
    }

    static string ReadString(string message)
    {
        Console.Write(message);
        return Console.ReadLine();
    }

    static void Task1()
    {
        Console.WriteLine("1. Animals");
        Console.WriteLine("2. Buyers");
        Console.WriteLine("3. Sales");

        int table = ReadInt("Выберите таблицу: ");

        switch (table)
        {
            case 1:
            {
                int id = ReadInt("Введите Id животного: ");
                string type = ReadString("Введите тип животного: ");
                string breed = ReadString("Введите породу: ");

                Animal animal = new Animal(id, type, breed);

                _context.Animals.Add(animal);

                _context.SaveChanges();
                break;
            }

            case 2:
            {
                int id = ReadInt("Введите Id покупателя: ");
                string name = ReadString("Введите имя покупателя: ");
                int age = ReadInt("Введите возраст: ");
                string address = ReadString("Введите адрес: ");

                Buyer buyer = new Buyer(id, name, age, address);

                _context.Buyers.Add(buyer);

                _context.SaveChanges();
                break;
            }

            case 3:
            {
                int saleId = ReadInt("Введите SaleId: ");
                int animalId = ReadInt("Введите AnimalId: ");
                int buyerId = ReadInt("Введите BuyerId: ");

                DateTime date;

                while (true)
                {
                    string dateInput = ReadString("Введите дату (дд.мм.гггг): ");

                    if (DateTime.TryParse(dateInput, out date))
                    {
                        break;
                    }

                    Console.WriteLine("Некорректная дата.");
                }

                int price = ReadInt("Введите цену: ");

                Sale sale = new Sale(
                    saleId,
                    animalId,
                    buyerId,
                    date,
                    price);

                _context.Sales.Add(sale);

                _context.SaveChanges();
                break;
            }

            default:
                Console.WriteLine("Такой таблицы нет.");
                break;
        }
    }

    static void Task2()
    {
        Console.WriteLine("1. Animals (ключ Id)");
        Console.WriteLine("2. Buyers (ключ Id)");
        Console.WriteLine("3. Sales (ключ SaleId)");

        int table = ReadInt("Выберите таблицу: ");

        switch (table)
        {
            case 1:
            {
                int id = ReadInt("Введите Id животного: ");

                Animal? animal = _context.Animals.FirstOrDefault(a => a.Id == id);

                if (animal == null)
                {
                    Console.WriteLine("Животное не найдено.");
                    return;
                }

                _context.Animals.Remove(animal);

                _context.SaveChanges();
                break;
            }

            case 2:
            {
                int id = ReadInt("Введите Id покупателя: ");

                Buyer? buyer = _context.Buyers.FirstOrDefault(b => b.Id == id);

                if (buyer == null)
                {
                    Console.WriteLine("Покупатель не найден.");
                    return;
                }

                _context.Buyers.Remove(buyer);

                _context.SaveChanges();
                break;
            }

            case 3:
            {
                int id = ReadInt("Введите SaleId продажи: ");

                Sale? sale = _context.Sales.FirstOrDefault(s => s.SaleId == id);

                if (sale == null)
                {
                    Console.WriteLine("Продажа не найдена.");
                    return;
                }

                _context.Sales.Remove(sale);

                _context.SaveChanges();
                break;
            }

            default:
                Console.WriteLine("Такой таблицы нет.");
                break;
        }
    }

    static void Task3()
    {
        // Получить список животных определённой породы
        string breed = ReadString("Введите породу животного: ");

        List<Animal> result = _context.Animals
            .Where(a => a.Breed == breed)
            .OrderBy(a => a.Type)
            .ToList();

        Console.WriteLine("Результат запроса:");

        if (result.Count == 0)
        {
            Console.WriteLine("Животные не найдены.");
            return;
        }

        foreach (Animal animal in result)
        {
            Console.WriteLine(animal);
        }
    }

    static void Task4()
    {
        // Получить список продаж с именами покупателей

        var result = _context.Sales
            .Join(
                _context.Buyers,
                sale => sale.BuyerId,
                buyer => buyer.Id,
                (sale, buyer) => new
                {
                    sale.SaleId,
                    sale.Date,
                    sale.Price,
                    BuyerName = buyer.Name
                })
            .ToList();

        Console.WriteLine("Список продаж:");

        if (result.Count == 0)
        {
            Console.WriteLine("Продажи не найдены.");
            return;
        }

        foreach (var s in result)
        {
            Console.WriteLine(
                $"Продажа №{s.SaleId}, " +
                $"Покупатель: {s.BuyerName}, " +
                $"Дата: {s.Date:dd.MM.yyyy}, " +
                $"Цена: {s.Price} руб.");
        }
    }

    static void Task5()
    {
        Console.WriteLine("Выберите запрос:");
        Console.WriteLine("1. Общая сумма покупок покупателя");
        Console.WriteLine("2. Количество проданных животных определённой породы");

        int choice = ReadInt("Введите номер запроса: ");

        switch (choice)
        {
            case 1:
            {
                int buyerId = ReadInt("Введите Id покупателя: ");

                var result = _context.Sales
                    .Join(
                        _context.Animals,
                        sale => sale.AnimalId,
                        animal => animal.Id,
                        (sale, animal) => new
                        {
                            Sale = sale,
                            Animal = animal
                        })
                    .Join(
                        _context.Buyers,
                        x => x.Sale.BuyerId,
                        buyer => buyer.Id,
                        (x, buyer) => new
                        {
                            x.Sale,
                            x.Animal,
                            Buyer = buyer
                        })
                    .Where(x => x.Buyer.Id == buyerId)
                    .Sum(x => x.Sale.Price);

                Console.WriteLine($"Общая сумма покупок покупателя №{buyerId}: {result} руб.");

                break;
            }

            case 2:
            {
                string breed = ReadString("Введите породу животного: ");

                int result = _context.Sales
                    .Join(
                        _context.Animals,
                        sale => sale.AnimalId,
                        animal => animal.Id,
                        (sale, animal) => new
                        {
                            Sale = sale,
                            Animal = animal
                        })
                    .Join(_context.Buyers,
                        x => x.Sale.BuyerId,
                        buyer => buyer.Id,
                        (x, buyer) => new
                        {
                            x.Sale,
                            x.Animal,
                            Buyer = buyer
                        })
                    .Count(x => x.Animal.Breed == breed);

                Console.WriteLine($"Количество проданных животных породы {breed}: {result}");

                break;
            }

            default:
                Console.WriteLine("Неверный номер запроса.");
                break;
        }
    }
}