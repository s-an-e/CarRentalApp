using System;
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    /// <summary>
    /// Сущность "Автомобиль" в системе проката
    /// </summary>
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public double PricePerDay { get; set; }
    }

    /// <summary>
    /// Бизнес-логика: хранение списка автомобилей, CRUD-операции
    /// и функции обработки данных
    /// </summary>
    public class Logic
    {
        private List<Car> cars;

        /// <summary>
        /// Создаёт объект бизнес-логики с пустым списком автомобилей
        /// </summary>
        public Logic()
        {
            cars = new List<Car>();
        }

        /// <summary>
        /// Добавляет автомобиль в список и автоматически присваивает ему Id
        /// </summary>
        /// <param name="car">Автомобиль, который нужно добавить</param>
        public void AddCar(Car car)
        {
            car.Id = cars.Count == 0 ? 1 : cars.Max(c => c.Id) + 1;
            cars.Add(car);
        }

        /// <summary>
        /// Возвращает список всех автомобилей
        /// </summary>
        /// <returns>Список объектов Car, если автомобилей нет - пустой список</returns>
        public List<Car> GetAllCars()
        {
            return cars;
        }

        /// <summary>
        /// Ищет автомобиль по его уникальному Id
        /// </summary>
        /// <param name="id">Id искомого автомобиля</param>
        /// <returns>Найденный автомобиль или null, если такого Id нет</returns>
        public Car GetCarById(int id)
        {
            return cars.FirstOrDefault(c => c.Id == id);
        }

        /// <summary>
        /// Изменяет марку, класс и цену существующего автомобиля
        /// </summary>
        /// <param name="id">Id автомобиля, который нужно изменить</param>
        /// <param name="updatedCar">Объект с новыми значениями марки, класса и цены</param>
        /// <exception cref="ArgumentException">Автомобиль с таким Id не найден</exception>
        public void UpdateCar(int id, Car updatedCar)
        {
            Car car = GetCarById(id);
            if (car == null)
                throw new ArgumentException($"Автомобиль с Id={id} не найден");

            car.Brand = updatedCar.Brand;
            car.Category = updatedCar.Category;
            car.PricePerDay = updatedCar.PricePerDay;
        }

        /// <summary>
        /// Удаляет автомобиль из списка по его Id
        /// </summary>
        /// <param name="id">Id автомобиля, который нужно удалить</param>
        /// <exception cref="ArgumentException">Автомобиль с таким Id не найден</exception>
        public void RemoveCar(int id)
        {
            Car car = GetCarById(id);
            if (car == null)
                throw new ArgumentException($"Автомобиль с Id={id} не найден");

            cars.Remove(car);
        }

        /// <summary>
        /// Заполняет список тестовыми автомобилями, чтобы не вводить данные вручную.
        /// Если в списке уже есть автомобили, ничего не делает
        /// </summary>
        public void SeedSampleData()
        {
            if (cars.Count > 0)
                return;

            AddCar(new Car { Brand = "Toyota Camry", Category = "Бизнес", PricePerDay = 3500 });
            AddCar(new Car { Brand = "Hyundai Solaris", Category = "Эконом", PricePerDay = 1500 });
            AddCar(new Car { Brand = "Kia Ceed", Category = "Средний", PricePerDay = 2200 });
            AddCar(new Car { Brand = "Toyota Land Cruiser", Category = "Внедорожник", PricePerDay = 6000 });
            AddCar(new Car { Brand = "Skoda Octavia", Category = "Средний", PricePerDay = 2000 });
        }

        /// <summary>
        /// БИЗНЕС-ФУНКЦИЯ 1. Считает среднюю цену аренды в сутки по всем автомобилям
        /// </summary>
        /// <returns>Средняя цена</returns>
        public double GetAveragePrice()
        {
            if (cars.Count == 0)
                return 0;

            return cars.Average(c => c.PricePerDay);
        }

        /// <summary>
        /// БИЗНЕС-ФУНКЦИЯ 2. Группирует автомобили по классу
        /// </summary>
        /// <returns>
        /// Словарь, где ключ - класс автомобиля, а значение - список автомобилей этого класса.
        /// </returns>
        public Dictionary<string, List<Car>> GroupByCategory()
        {
            return cars
                .GroupBy(c => c.Category)
                .ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}