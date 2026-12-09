using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter
{
    public static class CarMappingExtensions
    {
        public static CarDTO ToDto(this Car car) =>
            new CarDTO(car.Id, car.Brand, car.Category, car.PricePerDay);

        public static List<CarDTO> ToDtoList(this IEnumerable<Car> cars) =>
            cars.Select(c => c.ToDto()).ToList();
    }
}
