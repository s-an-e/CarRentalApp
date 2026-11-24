
using System;
using System.Collections.Generic;
using BusinessLogic;
using Model;
using Shared;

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
            RefreshView();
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
                Dictionary<string, List<Car>> modelGroups =
                    _model.GroupCars();

                Dictionary<string, List<CarDTO>> viewGroups =
                    new Dictionary<string, List<CarDTO>>();

                foreach (var group in modelGroups)
                {
                    List<CarDTO> cars = new List<CarDTO>();

                    foreach (Car car in group.Value)
                    {
                        cars.Add(new CarDTO(
                            car.Id,
                            car.Brand,
                            car.Category,
                            car.PricePerDay));
                    }

                    viewGroups.Add(group.Key, cars);
                }

                _view.ShowGroupedCars(viewGroups);
            }
            catch (Exception ex)
            {
                _view.ShowMessage(ex.Message);
            }
        }

        /// <summary>
        /// Реагирует на уведомление модели об изменении данных.
        /// </summary>
        private void Model_DataChanged(object sender, EventArgs e)
        {
            RefreshView();
        }

        /// <summary>
        /// Обновляет список автомобилей и среднюю стоимость.
        /// </summary>
        private void RefreshView()
        {
            try
            {
                List<Car> cars = _model.ReadAll();

                List<CarDTO> viewCars = new List<CarDTO>();

                foreach (Car car in cars)
                {
                    viewCars.Add(new CarDTO(
                        car.Id,
                        car.Brand,
                        car.Category,
                        car.PricePerDay));
                }

                _view.RedrawForm(viewCars);

                double averagePrice = _model.GetAveragePrice();

                _view.ShowAveragePrice(averagePrice);
            }
            catch (Exception ex)
            {
                _view.ShowMessage(ex.Message);
            }
        }
    }
}
