using Shared;
using System.Collections.Generic;
using System.ComponentModel;

namespace ViewModel
{
    /// <summary>
    /// Группа автомобилей одного класса для отображения
    /// результата бизнес-функции группировки.
    /// </summary>
    public class CarGroup
    {
        /// <summary>
        /// Название группы (класс автомобиля).
        /// </summary>
        public string Category { get; }

        /// <summary>
        /// Автомобили, входящие в группу.
        /// </summary>
        public BindingList<CarDTO> Cars { get; }

        /// <summary>
        /// Создаёт группу автомобилей.
        /// </summary>
        /// <param name="category">Название группы.</param>
        /// <param name="cars">Автомобили группы.</param>
        public CarGroup(string category, List<CarDTO> cars)
        {
            Category = category;
            Cars = new BindingList<CarDTO>(cars);
        }
    }
}
