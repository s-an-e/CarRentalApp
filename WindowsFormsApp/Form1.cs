using Abstractions;
using BusinessLogic;
using Model;
using Ninject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class Form1 : Form
    {
        private IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
        private ILogic<Car> logic;
        private IGroupingRule<Car> groupingRule;
        private BindingSource carsBindingSource = new BindingSource();

        private Button[] _rotateButtons;

        /// <summary>
        /// Создаёт главное окно и настраивает таблицу
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            dgvCars.DataSource = carsBindingSource;
            logic = ninjectKernel.Get<ILogic<Car>>();
            groupingRule = ninjectKernel.Get<IGroupingRule<Car>>();

            dgvCars.AllowUserToAddRows = false;
            dgvCars.AllowUserToDeleteRows = false;
            dgvCars.ReadOnly = true;
            dgvCars.MultiSelect = false;
            dgvCars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            _rotateButtons = new[] { btnEdit, btnAdd, btnDelete, btnGroupByCategory };
            RefreshGrid();
        }

        /// <summary>
        /// Перечитывает список автомобилей из бизнес-логики, обновляет таблицу и надпись со средней ценой
        /// </summary>
        private void RefreshGrid()
        {
            carsBindingSource.DataSource = logic.ReadAll();
            carsBindingSource.ResetBindings(false);

            double avg = logic.GetAveragePrice();
            lblAveragePrice.Text = $"Средняя цена: {avg:F2} руб/сутки";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Открывает окно ввода
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();

            if (form2.ShowDialog() == DialogResult.OK)
            {
                logic.Add(form2.ResultCar);
                RefreshGrid();
            }
        }

        /// <summary>
        /// Открывает окно редактирования
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            Car selectedCar = dgvCars.CurrentRow?.DataBoundItem as Car;

            if (selectedCar == null)
            {
                MessageBox.Show("Выберите автомобиль в таблице.");
                return;
            }

            Form2 form2 = new Form2(selectedCar);

            if (form2.ShowDialog() == DialogResult.OK)
            {
                form2.ResultCar.Id = selectedCar.Id;
                logic.Update(form2.ResultCar);
                RefreshGrid();
            }
        }

        /// <summary>
        /// Удаляет выбранный в таблице автомобиль
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Car selectedCar = dgvCars.CurrentRow?.DataBoundItem as Car;

            if (selectedCar == null)
            {
                MessageBox.Show("Выберите автомобиль в таблице.");
                return;
            }

            logic.Delete(selectedCar.Id);
            RefreshGrid();
        }

        /// <summary>
        /// Показывает автомобили, сгруппированные по классу
        /// </summary>
        private void btnGroupByCategory_Click(object sender, EventArgs e)
        {
            var grouped = logic.GroupCars(groupingRule);

            if (grouped.Count == 0)
            {
                MessageBox.Show("Список пуст.");
                return;
            }

            string message = "";
            foreach (var group in grouped)
            {
                message += $"Класс: {group.Key}\n";
                foreach (Car car in group.Value)
                {
                    message += $"  {car.Brand} — {car.PricePerDay} руб/сутки\n";
                }
                message += "\n";
            }

            MessageBox.Show(message, "Группировка по классам");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Запоминаем текущие позиции
            var positions = _rotateButtons.Select(b => b.Location).ToArray();

            // Сдвигаем: каждая кнопка получает позицию следующей,
            // последняя — позицию первой
            for (int i = 0; i < _rotateButtons.Length; i++)
            {
                int next = (i + 1) % _rotateButtons.Length;
                _rotateButtons[next].Location = positions[i];
            }
        }

        private void dgvCars_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}