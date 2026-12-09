using BusinessLogic;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Presenter
{
    /// <summary>
    /// Presenter управляет взаимодействием между
    /// представлением и моделью приложения.
    /// </summary>
    public class CarPresenter
    {
        private readonly IView _view;
        private readonly IModel _model;

        /// <summary>
        /// Создаёт Presenter и подписывается
        /// на события представления и модели.
        /// </summary>
        public CarPresenter(IView view, IModel model)
        {
            _view = view;
            _model = model;

            // Подписка на события представления.
            _view.AddDataEvent += AddCar;
            _view.UpdateDataEvent += UpdateCar;
            _view.DeleteDataEvent += DeleteCar;
            _view.GroupDataEvent += GroupCars;

            // Подписка на изменение данных модели.
            _model.DataChanged += Model_DataChanged;

            // Первоначальная загрузка данных.
            _model.OnDataChanged();
        }

        /// <summary>
        /// Добавляет автомобиль.
        /// </summary>
        private void AddCar(CarDTO carDTO)
        {
            try
            {
                Car car = new Car
                {
                    Brand = carDTO.Brand,
                    Category = carDTO.Category,
                    PricePerDay = carDTO.PricePerDay
                };

                _model.Add(car);
            }
            catch (Exception ex)
            {
                _view.ShowMessage(ex.Message);
            }
        }

        /// <summary>
        /// Изменяет данные автомобиля.
        /// </summary>
        private void UpdateCar(CarDTO carDTO)
        {
            try
            {
                Car car = new Car
                {
                    Id = carDTO.Id,
                    Brand = carDTO.Brand,
                    Category = carDTO.Category,
                    PricePerDay = carDTO.PricePerDay
                };

                _model.Update(car);
            }
            catch (Exception ex)
            {
                _view.ShowMessage(ex.Message);
            }
        }

        /// <summary>
        /// Удаляет автомобиль по идентификатору.
        /// </summary>
        private void DeleteCar(CarDTO carDTO)
        {
            try
            {
                _model.Delete(carDTO.Id);
            }
            catch (Exception ex)
            {
                _view.ShowMessage(ex.Message);
            }
        }

        /// <summary>
        /// Получает сгруппированные автомобили.
        /// </summary>
        private void GroupCars()
        {
            try
            {
                Dictionary<string, List<CarDTO>> viewGroups = _model.GroupCars().ToDictionary(g => g.Key, g => g.Value.ToDtoList());
                _view.ShowGroupedCars(viewGroups);
            }
            catch (Exception ex)
            {
                _view.ShowMessage(ex.Message);
            }
        }

        /// <summary>
        /// Реагирует на уведомление модели об изменении данных.
        /// Обновляет список автомобилей и среднюю стоимость.
        /// </summary>
        private void Model_DataChanged(object sender, CarsChangedEventArgs e)
        {
            try
            {
                _view.RedrawForm(e.Cars.ToDtoList());
                _view.ShowAveragePrice(e.AveragePrice);
            }
            catch (Exception ex)
            {
                _view.ShowMessage(ex.Message);
            }
        }
    }
}
