using System;
using System.Collections.Generic;
using Model;
using BusinessLogical;

namespace ConsoleApp
{
    class Program
    {
        static Logic logic = new Logic();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            logic.SeedSampleData();
            bool exit = false;

            while (!exit)
            {
                PrintMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddCar();
                        break;
                    case "2":
                        ShowAllCars();
                        break;
                    case "3":
                        UpdateCar();
                        break;
                    case "4":
                        RemoveCar();
                        break;
                    case "5":
                        ShowAveragePrice();
                        break;
                    case "6":
                        ShowGroupedByCategory();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню.\n");
                        break;
                }
            }
        }

        static void PrintMenu()
        {
            Console.WriteLine("===== Прокат автомобилей =====");
            Console.WriteLine("1. Добавить автомобиль");
            Console.WriteLine("2. Показать все автомобили");
            Console.WriteLine("3. Изменить автомобиль");
            Console.WriteLine("4. Удалить автомобиль");
            Console.WriteLine("5. Средняя цена аренды");
            Console.WriteLine("6. Группировка по классу");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");
        }

        static void AddCar()
        {
            Console.Write("Марка: ");
            string brand = Console.ReadLine();

            Console.Write("Класс (Эконом/Средний/Бизнес/Внедорожник): ");
            string category = Console.ReadLine();

            Console.Write("Цена аренды в сутки: ");
            double price = double.Parse(Console.ReadLine());

            Car car = new Car
            {
                Brand = brand,
                Category = category,
                PricePerDay = price
            };

            logic.AddCar(car);
            Console.WriteLine($"Добавлено. Id = {car.Id}\n");
        }

        static void ShowAllCars()
        {
            List<Car> cars = logic.GetAllCars();

            if (cars.Count == 0)
            {
                Console.WriteLine("Список пуст.\n");
                return;
            }

            foreach (Car car in cars)
            {
                Console.WriteLine($"Id={car.Id} | {car.Brand} | {car.Category} | {car.PricePerDay} руб/сутки");
            }
            Console.WriteLine();
        }

        static void UpdateCar()
        {
            Console.Write("Id автомобиля для изменения: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Новая марка: ");
            string brand = Console.ReadLine();

            Console.Write("Новый класс (Эконом/Средний/Бизнес/Внедорожник): ");
            string category = Console.ReadLine();

            Console.Write("Новая цена аренды в сутки: ");
            double price = double.Parse(Console.ReadLine());

            try
            {
                logic.UpdateCar(id, new Car { Brand = brand, Category = category, PricePerDay = price });
                Console.WriteLine("Изменено.\n");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message + "\n");
            }
        }

        static void RemoveCar()
        {
            Console.Write("Id автомобиля для удаления: ");
            int id = int.Parse(Console.ReadLine());

            try
            {
                logic.RemoveCar(id);
                Console.WriteLine("Удалено.\n");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message + "\n");
            }
        }

        static void ShowAveragePrice()
        {
            double avg = logic.GetAveragePrice();
            Console.WriteLine($"Средняя цена аренды: {avg:F2} руб/сутки\n");
        }

        static void ShowGroupedByCategory()
        {
            var grouped = logic.GroupByCategory();

            if (grouped.Count == 0)
            {
                Console.WriteLine("Список пуст.\n");
                return;
            }

            foreach (var group in grouped)
            {
                Console.WriteLine($"Класс: {group.Key}");
                foreach (Car car in group.Value)
                {
                    Console.WriteLine($"  Id={car.Id} | {car.Brand} | {car.PricePerDay} руб/сутки");
                }
            }
            Console.WriteLine();
        }
    }
}