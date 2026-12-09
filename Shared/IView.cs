
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Делегат для передачи данных автомобиля
    /// при добавлении нового автомобиля.
    /// </summary>
    public delegate void AddDataDelegate(CarDTO car);

    /// <summary>
    /// Делегат для передачи данных автомобиля
    /// при изменении существующего автомобиля.
    /// </summary>
    public delegate void UpdateDataDelegate(CarDTO car);

    /// <summary>
    /// Делегат для передачи идентификатора автомобиля
    /// при его удалении.
    /// </summary>
    public delegate void DeleteDataDelegate(CarDTO car);

    /// <summary>
    /// Делегат для вызова группировки автомобилей.
    /// </summary>
    public delegate void GroupDataDelegate();


    /// <summary>
    /// Интерфейс представления, определяющий события
    /// пользовательских действий и методы отображения данных.
    /// </summary>
    public interface IView
    {
        /// <summary>
        /// Событие добавления нового автомобиля.
        /// </summary>
        event AddDataDelegate AddDataEvent;

        /// <summary>
        /// Событие изменения существующего автомобиля.
        /// </summary>
        event UpdateDataDelegate UpdateDataEvent;

        /// <summary>
        /// Событие удаления автомобиля.
        /// </summary>
        event DeleteDataDelegate DeleteDataEvent;

        /// <summary>
        /// Событие группировки автомобилей по классу.
        /// </summary>
        event GroupDataDelegate GroupDataEvent;

        /// <summary>
        /// Запускает отображение
        /// </summary>
        void Run();

        /// <summary>
        /// Обновляет отображение списка автомобилей.
        /// </summary>
        /// <param name="data">
        /// Коллекция автомобилей для отображения.
        /// </param>
        void RedrawForm(IEnumerable<CarDTO> data);

        /// <summary>
        /// Отображает среднюю стоимость аренды автомобилей.
        /// </summary>
        /// <param name="averagePrice">
        /// Средняя стоимость аренды за сутки.
        /// </param>
        void ShowAveragePrice(double averagePrice);

        /// <summary>
        /// Отображает автомобили, сгруппированные по классу.
        /// </summary>
        /// <param name="groupedCars">
        /// Словарь, содержащий группы автомобилей.
        /// </param>
        void ShowGroupedCars(
            Dictionary<string, List<CarDTO>> groupedCars);

        /// <summary>
        /// Отображает сообщение пользователю.
        /// </summary>
        /// <param name="message">
        /// Текст сообщения.
        /// </param>
        void ShowMessage(string message);
    }
}
