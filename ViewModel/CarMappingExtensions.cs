using Model;
using Shared;
using System.Collections.Generic;
using System.Linq;

namespace ViewModel
{
    /// <summary>
    /// Преобразования между доменной сущностью автомобиля
    /// и DTO, с которым работают ViewModel и представление.
    /// </summary>
    public static class CarMappingExtensions
    {
        /// <summary>
        /// Преобразует доменный автомобиль в DTO.
        /// </summary>
        /// <param name="car">Доменный автомобиль.</param>
        /// <returns>DTO автомобиля.</returns>
        public static CarDTO ToDto(this Car car)
        {
            return new CarDTO(
                car.Id,
                car.Brand,
                car.Category,
                car.PricePerDay);
        }

        /// <summary>
        /// Преобразует коллекцию доменных автомобилей в список DTO.
        /// </summary>
        /// <param name="cars">Доменные автомобили.</param>
        /// <returns>Список DTO автомобилей.</returns>
        public static List<CarDTO> ToDtoList(this IEnumerable<Car> cars)
        {
            return cars.Select(car => car.ToDto()).ToList();
        }

        /// <summary>
        /// Преобразует DTO автомобиля в доменную сущность.
        /// </summary>
        /// <param name="carDTO">DTO автомобиля.</param>
        /// <returns>Доменный автомобиль.</returns>
        public static Car ToModel(this CarDTO carDTO)
        {
            return new Car
            {
                Id = carDTO.Id,
                Brand = carDTO.Brand,
                Category = carDTO.Category,
                PricePerDay = carDTO.PricePerDay
            };
        }
    }
}
