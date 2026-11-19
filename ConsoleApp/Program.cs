using BusinessLogic;
using Model;
using Ninject;
using System;
using System.Collections.Generic;
using System.Globalization;
using Abstractions;

namespace ConsoleApp
{
    class Program
    {
        static IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
        static ILogic<Car> logic = ninjectKernel.Get<ILogic<Car>>();

        static IGroupingRule<Car> groupingRule = ninjectKernel.Get<IGroupingRule<Car>>();

        static readonly string[] Categories = { "Эконом", "Средний", "Бизнес", "Внедорожник" };

        /// <summary>
        /// Точка входа
        /// </summary>
        /// <param name="args">Аргументы командной строки</param>
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool exit = false;

            while (!exit)
            {
                ShowAllCars();
                ShowAveragePrice();
                PrintMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddCar();
                        break;
                    case "2":
                        UpdateCar();
                        break;
                    case "3":
                        RemoveCar();
                        break;
                    case "4":
                        ShowGroupedByCategory();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню.\n");
                        break;
                }
                Console.WriteLine("Введите что-нибудь для продолжения.");
                Console.ReadLine();
                Console.Clear();
            }
        }

        /// <summary>
        /// Печатает пункты главного меню
        /// </summary>
        static void PrintMenu()
        {
            Console.WriteLine("===== Прокат автомобилей =====");
            Console.WriteLine("1. Добавить автомобиль");
            Console.WriteLine("2. Изменить автомобиль");
            Console.WriteLine("3. Удалить автомобиль");
            Console.WriteLine("4. Группировка по классу");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");
        }

        /// <summary>
        /// Запрашивает у пользователя данные нового автомобиля и добавляет их в список
        /// </summary>
        static void AddCar()
        {
            string brand = ReadText("Марка: ");
            string category = ReadCategory("Класс (" + string.Join("/", Categories) + "): ");
            double price = ReadPrice("Цена аренды в сутки: ");

            Car car = new Car
            {
                Brand = brand,
                Category = category,
                PricePerDay = price
            };

            logic.Add(car);
            Console.WriteLine($"Добавлено. Id = {car.Id}\n");
        }

        /// <summary>
        /// Выводит список всех автомобилей
        /// </summary>
        static void ShowAllCars()
        {
            List<Car> cars = logic.ReadAll();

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

        /// <summary>
        /// Запрашивает Id и новые данные автомобиля и изменяет выбранный автомобиль
        /// </summary>
        static void UpdateCar()
        {
            int id = ReadInt("Id автомобиля для изменения: ");

            if (logic.ReadById(id) == null)
            {
                Console.WriteLine($"Автомобиль с Id={id} не найден\n");
                return;
            }

            string brand = ReadText("Новая марка: ");
            string category = ReadCategory("Новый класс (" + string.Join("/", Categories) + "): ");
            double price = ReadPrice("Новая цена аренды в сутки: ");

            try
            {
                logic.Update(new Car { Id = id, Brand = brand, Category = category, PricePerDay = price });
                Console.WriteLine("Изменено.\n");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message + "\n");
            }
        }

        /// <summary>
        /// Запрашивает Id и удаляет автомобиль с таким Id
        /// </summary>
        static void RemoveCar()
        {
            int id = ReadInt("Id автомобиля для удаления: ");

            try
            {
                logic.Delete(id);
                Console.WriteLine("Удалено.\n");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message + "\n");
            }
        }

        /// <summary>
        /// Выводит среднюю цену аренды по всем автомобилям
        /// </summary>
        static void ShowAveragePrice()
        {
            double avg = logic.GetAveragePrice();
            Console.WriteLine($"Средняя цена аренды: {avg:F2} руб/сутки\n");
        }

        /// <summary>
        /// Выводит автомобили, сгруппированные по классу
        /// </summary>
        static void ShowGroupedByCategory()
        {
            var grouped = logic.GroupCars(groupingRule);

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

        /// <summary>
        /// Запрашивает непустую строку
        /// </summary>
        /// <param name="prompt">Текст приглашения к вводу</param>
        /// <returns>Введённая строка без пробелов по краям</returns>
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Поле не может быть пустым!");
            }
        }

        /// <summary>
        /// Запрашивает класс автомобиля
        /// </summary>
        /// <param name="prompt">Текст приглашения к вводу</param>
        /// <returns>Класс автомобиля</returns>
        static string ReadCategory(string prompt)
        {
            while (true)
            {
                string input = ReadText(prompt);

                foreach (string category in Categories)
                {
                    if (string.Equals(category, input, StringComparison.CurrentCultureIgnoreCase))
                        return category;
                }

                Console.WriteLine("Допустимые классы: " + string.Join(", ", Categories));
            }
        }

        /// <summary>
        /// Запрашивает целое число
        /// </summary>
        /// <param name="prompt">Текст приглашения к вводу</param>
        /// <returns>Введённое целое число</returns>
        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Введите целое число!");
            }
        }

        /// <summary>
        /// Запрашивает цену
        /// </summary>
        /// <param name="prompt">Текст приглашения к вводу</param>
        /// <returns>Введённая цена</returns>
        static double ReadPrice(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                bool parsed =
                    double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double value) ||
                    double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

                if (parsed && value > 0 && !double.IsInfinity(value))
                    return value;

                Console.WriteLine("Введите положительное число (например, 2500 или 2500,50)!");
            }
        }
    }
}