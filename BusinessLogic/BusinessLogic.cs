using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abstractions;

namespace BusinessLogic
{
    public class Logic : ILogic<Car>
    {
        private readonly IRepository<Car> _crud;
        private readonly ILogicAnalitic _analytics;
        private readonly ILogicGroup<Car> _grouping;

        public Logic(IRepository<Car> crud, ILogicAnalitic analytics, ILogicGroup<Car> grouping)
            => (_crud, _analytics, _grouping) = (crud, analytics, grouping);

        public void Add(Car car) => _crud.Add(car);
        public List<Car> ReadAll() => _crud.ReadAll();
        public Car ReadById(int id) => _crud.ReadById(id);
        public void Update(Car updatedCar) => _crud.Update(updatedCar);
        public void Delete (int id) => _crud.Delete(id);
        public double GetAveragePrice() => _analytics.GetAveragePrice();
        public Dictionary<string, List<Car>> GroupCars(IGroupingRule<Car> rule) => _grouping.GroupCars(rule);
    }
}
