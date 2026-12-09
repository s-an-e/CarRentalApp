
using System;
using System.Collections.Generic;
using Model;

namespace BusinessLogic
{
    /// <summary>
    /// Интерфейс модели, предоставляющий Presenter
    /// доступ к бизнес-логике приложения.
    /// </summary>
    public interface IModel
    {
        /// <summary>
        /// Событие, возникающее после изменения данных автомобилей.
        /// </summary>
        event EventHandler<CarsChangedEventArgs> DataChanged;

        /// <summary>
        /// Сообщает подписчикам об изменении данных.
        /// </summary>
        void OnDataChanged();

        /// <summary>
        /// Добавляет новый автомобиль.
        /// </summary>
        /// <param name="car">Добавляемый автомобиль.</param>
        void Add(Car car);

        /// <summary>
        /// Возвращает список всех автомобилей.
        /// </summary>
        List<Car> ReadAll();

        /// <summary>
        /// Возвращает автомобиль по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор автомобиля.</param>
        Car ReadById(int id);

        /// <summary>
        /// Изменяет данные существующего автомобиля.
        /// </summary>
        /// <param name="car">Автомобиль с обновлёнными данными.</param>
        void Update(Car car);

        /// <summary>
        /// Удаляет автомобиль по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор удаляемого автомобиля.</param>
        void Delete(int id);

        /// <summary>
        /// Вычисляет среднюю стоимость аренды автомобиля за сутки.
        /// </summary>
        double GetAveragePrice();

        /// <summary>
        /// Группирует автомобили по категориям.
        /// </summary>
        Dictionary<string, List<Car>> GroupCars();
    }
}
