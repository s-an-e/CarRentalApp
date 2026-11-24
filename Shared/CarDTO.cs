
namespace Shared
{
    /// <summary>
    /// DTO для передачи информации об автомобиле
    /// между компонентами приложения.
    /// </summary>
    public class CarDTO
    {
        public int Id { get; }
        public string Brand { get; }
        public string Category { get; }
        public double PricePerDay { get; }

        /// <summary>
        /// Конструктор для добавления автомобиля.
        /// </summary>
        public CarDTO(string brand, string category, double pricePerDay)
        {
            Brand = brand;
            Category = category;
            PricePerDay = pricePerDay;
        }

        /// <summary>
        /// Конструктор для удаления автомобиля по Id.
        /// </summary>
        public CarDTO(int id)
        {
            Id = id;
        }

        /// <summary>
        /// Конструктор для передачи полной информации
        /// об автомобиле.
        /// </summary>
        public CarDTO(
            int id,
            string brand,
            string category,
            double pricePerDay)
        {
            Id = id;
            Brand = brand;
            Category = category;
            PricePerDay = pricePerDay;
        }
    }
}
