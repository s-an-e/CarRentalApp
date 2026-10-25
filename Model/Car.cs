using Abstractions;

namespace Model
{
    /// <summary>
    /// Сущность "Автомобиль" в системе проката
    /// Реализует <see cref="IDomainObject"/>
    /// </summary>
    public class Car : IDomainObject
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public double PricePerDay { get; set; }
    }
}