using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Shared;

namespace WindowsFormsApp
{
    /// <summary>
    /// Главное представление приложения.
    /// Реализует интерфейс IView для взаимодействия с Presenter.
    /// </summary>
    public partial class Form1 : Form, IView
    {
        private BindingSource carsBindingSource = new BindingSource();

        private Button[] _rotateButtons;

        public event AddDataDelegate AddDataEvent;
        public event UpdateDataDelegate UpdateDataEvent;
        public event DeleteDataDelegate DeleteDataEvent;
        public event GroupDataDelegate GroupDataEvent;

        /// <summary>
        /// Создаёт главное окно и настраивает таблицу.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            dgvCars.DataSource = carsBindingSource;

            dgvCars.AllowUserToAddRows = false;
            dgvCars.AllowUserToDeleteRows = false;
            dgvCars.ReadOnly = true;
            dgvCars.MultiSelect = false;
            dgvCars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            _rotateButtons = new[]
            {
                btnEdit,
                btnAdd,
                btnDelete,
                btnGroupByCategory
            };
        }

        /// <summary>
        /// Запуск приложения
        /// </summary>
        public void Run()
        {
            Application.Run(this);
        }

        /// <summary>
        /// Отображает переданный список автомобилей.
        /// </summary>
        public void RedrawForm(IEnumerable<CarDTO> data)
        {
            carsBindingSource.DataSource = data.ToList();
            carsBindingSource.ResetBindings(false);
        }

        /// <summary>
        /// Отображает среднюю стоимость аренды.
        /// </summary>
        public void ShowAveragePrice(double averagePrice)
        {
            lblAveragePrice.Text =
                $"Средняя цена: {averagePrice:F2} руб/сутки";
        }

        /// <summary>
        /// Отображает автомобили, сгруппированные по классам.
        /// </summary>
        public void ShowGroupedCars(
            Dictionary<string, List<CarDTO>> groupedCars)
        {
            if (groupedCars.Count == 0)
            {
                ShowMessage("Список пуст.");
                return;
            }

            StringBuilder message = new StringBuilder();

            foreach (var group in groupedCars)
            {
                message.AppendLine($"Класс: {group.Key}");

                foreach (CarDTO car in group.Value)
                {
                    message.AppendLine(
                        $"  {car.Brand} — {car.PricePerDay} руб/сутки");
                }

                message.AppendLine();
            }

            MessageBox.Show(
                message.ToString(),
                "Группировка по классам");
        }

        /// <summary>
        /// Выводит сообщение пользователю.
        /// </summary>
        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        /// <summary>
        /// Открывает окно добавления автомобиля
        /// и генерирует событие для Presenter.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (Form2 form2 = new Form2())
            {
                if (form2.ShowDialog() == DialogResult.OK &&
                    form2.ResultCar != null)
                {
                    AddDataEvent?.Invoke(form2.ResultCar);
                }
            }
        }

        /// <summary>
        /// Открывает окно редактирования автомобиля
        /// и генерирует событие для Presenter.
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            CarDTO selectedCar =
                dgvCars.CurrentRow?.DataBoundItem as CarDTO;

            if (selectedCar == null)
            {
                ShowMessage("Выберите автомобиль в таблице.");
                return;
            }

            using (Form2 form2 = new Form2(selectedCar))
            {
                if (form2.ShowDialog() == DialogResult.OK &&
                    form2.ResultCar != null)
                {
                    UpdateDataEvent?.Invoke(form2.ResultCar);
                }
            }
        }

        /// <summary>
        /// Генерирует событие удаления выбранного автомобиля.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            CarDTO selectedCar =
                dgvCars.CurrentRow?.DataBoundItem as CarDTO;

            if (selectedCar == null)
            {
                ShowMessage("Выберите автомобиль в таблице.");
                return;
            }

            DeleteDataEvent?.Invoke(new CarDTO(selectedCar.Id));
        }

        /// <summary>
        /// Генерирует событие группировки автомобилей.
        /// </summary>
        private void btnGroupByCategory_Click(object sender, EventArgs e)
        {
            GroupDataEvent?.Invoke();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var positions = _rotateButtons
                .Select(b => b.Location)
                .ToArray();

            for (int i = 0; i < _rotateButtons.Length; i++)
            {
                int next = (i + 1) % _rotateButtons.Length;
                _rotateButtons[next].Location = positions[i];
            }
        }

        private void dgvCars_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}
