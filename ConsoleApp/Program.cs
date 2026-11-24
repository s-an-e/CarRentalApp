using BusinessLogic;
using Ninject;
using Presenter;
using Shared;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace ConsoleApp
{
    /// <summary>
    /// Точка входа консольного приложения.
    /// </summary>
    internal static class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using (IKernel kernel =
                new StandardKernel(new SimpleConfigModule()))
            {
                IModel model = kernel.Get<IModel>();

                ConsoleView view = new ConsoleView();

                CarPresenter presenter =
                    new CarPresenter(view, model);

                view.Run();
            }
        }
    }

    /// <summary>
    /// Консольное представление приложения.
    /// Реализует интерфейс IView.
    /// </summary>
    public class ConsoleView : IView
    {
        private static readonly string[] Categories =
        {
            "Эконом",
            "Средний",
            "Бизнес",
            "Внедорожник"
        };

        private List<CarDTO> _cars = new List<CarDTO>();
        private double _averagePrice;

        public event AddDataDelegate AddDataEvent;
        public event UpdateDataDelegate UpdateDataEvent;
        public event DeleteDataDelegate DeleteDataEvent;
        public event GroupDataDelegate GroupDataEvent;

        /// <summary>
        /// Запускает главное меню приложения.
        /// </summary>
        public void Run()
        {
            bool exit = false;
            bool firstIteration = true;

            while (!exit)
            {
                if (!firstIteration)
                {
                    DisplayCurrentData();
                }

                firstIteration = false;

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
                        GroupDataEvent?.Invoke();
                        break;

                    case "0":
                        exit = true;
                        break;

                    default:
                        ShowMessage("Неверный пункт меню.\n");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine(
                        "Введите что-нибудь для продолжения.");

                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        /// <summary>
        /// Выводит главное меню.
        /// </summary>
        private void PrintMenu()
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
        /// Запрашивает данные нового автомобиля
        /// и вызывает событие добавления.
        /// </summary>
        private void AddCar()
        {
            string brand = ReadText("Марка: ");

            string category = ReadCategory(
                "Класс (" + string.Join("/", Categories) + "): ");

            double price = ReadPrice(
                "Цена аренды в сутки: ");

            CarDTO car = new CarDTO(
                brand,
                category,
                price);

            AddDataEvent?.Invoke(car);
        }

        /// <summary>
        /// Запрашивает данные автомобиля для изменения
        /// и вызывает соответствующее событие.
        /// </summary>
        private void UpdateCar()
        {
            int id = ReadInt(
                "Id автомобиля для изменения: ");

            string brand = ReadText("Новая марка: ");

            string category = ReadCategory(
                "Новый класс (" + string.Join("/", Categories) + "): ");

            double price = ReadPrice(
                "Новая цена аренды в сутки: ");

            CarDTO car = new CarDTO(
                id,
                brand,
                category,
                price);

            UpdateDataEvent?.Invoke(car);
        }

        /// <summary>
        /// Запрашивает Id автомобиля и вызывает событие удаления.
        /// </summary>
        private void RemoveCar()
        {
            int id = ReadInt(
                "Id автомобиля для удаления: ");

            CarDTO car = new CarDTO(id);

            DeleteDataEvent?.Invoke(car);
        }

        /// <summary>
        /// Отображает список автомобилей.
        /// </summary>
        public void RedrawForm(IEnumerable<CarDTO> data)
        {
            _cars = new List<CarDTO>(data);

            DisplayCars();
        }

        /// <summary>
        /// Отображает среднюю стоимость аренды.
        /// </summary>
        public void ShowAveragePrice(double averagePrice)
        {
            _averagePrice = averagePrice;

            DisplayAveragePrice();
        }

        /// <summary>
        /// Отображает автомобили, сгруппированные по категориям.
        /// </summary>
        public void ShowGroupedCars(
            Dictionary<string, List<CarDTO>> groupedCars)
        {
            Console.WriteLine(
                "===== Группировка по классу =====");

            if (groupedCars.Count == 0)
            {
                Console.WriteLine("Список пуст.\n");
                return;
            }

            foreach (var group in groupedCars)
            {
                Console.WriteLine($"Класс: {group.Key}");

                foreach (CarDTO car in group.Value)
                {
                    Console.WriteLine(
                        $"  Id={car.Id} | {car.Brand} | " +
                        $"{car.PricePerDay} руб/сутки");
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Выводит сообщение пользователю.
        /// </summary>
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        /// <summary>
        /// Повторно отображает текущие данные.
        /// </summary>
        private void DisplayCurrentData()
        {
            DisplayCars();
            DisplayAveragePrice();
        }

        /// <summary>
        /// Выводит список автомобилей.
        /// </summary>
        private void DisplayCars()
        {
            Console.WriteLine(
                "===== Список автомобилей =====");

            if (_cars.Count == 0)
            {
                Console.WriteLine("Список пуст.\n");
                return;
            }

            foreach (CarDTO car in _cars)
            {
                Console.WriteLine(
                    $"Id={car.Id} | {car.Brand} | " +
                    $"{car.Category} | " +
                    $"{car.PricePerDay} руб/сутки");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Выводит среднюю стоимость аренды.
        /// </summary>
        private void DisplayAveragePrice()
        {
            Console.WriteLine(
                $"Средняя цена аренды: {_averagePrice:F2} руб/сутки\n");
        }

        /// <summary>
        /// Запрашивает непустую строку.
        /// </summary>
        private string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine(
                    "Поле не может быть пустым!");
            }
        }

        /// <summary>
        /// Запрашивает допустимую категорию автомобиля.
        /// </summary>
        private string ReadCategory(string prompt)
        {
            while (true)
            {
                string input = ReadText(prompt);

                foreach (string category in Categories)
                {
                    if (string.Equals(
                        category,
                        input,
                        StringComparison.CurrentCultureIgnoreCase))
                    {
                        return category;
                    }
                }

                Console.WriteLine(
                    "Допустимые классы: " +
                    string.Join(", ", Categories));
            }
        }

        /// <summary>
        /// Запрашивает целое число.
        /// </summary>
        private int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(
                    Console.ReadLine(),
                    out int value))
                {
                    return value;
                }

                Console.WriteLine(
                    "Введите целое число!");
            }
        }

        /// <summary>
        /// Запрашивает положительную стоимость аренды.
        /// </summary>
        private double ReadPrice(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string input = Console.ReadLine();

                bool parsed =
                    double.TryParse(
                        input,
                        NumberStyles.Float,
                        CultureInfo.CurrentCulture,
                        out double value) ||

                    double.TryParse(
                        input,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out value);

                if (parsed &&
                    value > 0 &&
                    !double.IsInfinity(value))
                {
                    return value;
                }

                Console.WriteLine(
                    "Введите положительное число " +
                    "(например, 2500 или 2500,50)!");
            }
        }
    }
}
