using System;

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
}