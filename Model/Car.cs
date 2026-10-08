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

        public Logic()
        {
            cars = new List<Car>();
        }

        public void AddCar(Car car)
        {
            car.Id = cars.Count == 0 ? 1 : cars.Max(c => c.Id) + 1;
            cars.Add(car);
        }

        public List<Car> GetAllCars()
        {
            return cars;
        }

        public Car GetCarById(int id)
        {
            return cars.FirstOrDefault(c => c.Id == id);
        }

        // UPDATE
        public void UpdateCar(int id, Car updatedCar)
        {
            Car car = GetCarById(id);
            if (car == null)
                throw new ArgumentException($"Автомобиль с Id={id} не найден");

            car.Brand = updatedCar.Brand;
            car.Category = updatedCar.Category;
            car.PricePerDay = updatedCar.PricePerDay;
        }

        // DELETE
        public void RemoveCar(int id)
        {
            Car car = GetCarById(id);
            if (car == null)
                throw new ArgumentException($"Автомобиль с Id={id} не найден");

            cars.Remove(car);
        }

        // Тестовые данные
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

        // БИЗНЕС-ФУНКЦИЯ 1: средняя цена аренды
        public double GetAveragePrice()
        {
            if (cars.Count == 0)
                return 0;

            return cars.Average(c => c.PricePerDay);
        }

        // БИЗНЕС-ФУНКЦИЯ 2: группировка по классу авто
        public Dictionary<string, List<Car>> GroupByCategory()
        {
            return cars
                .GroupBy(c => c.Category)
                .ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}