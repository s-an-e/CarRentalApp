using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Model;

namespace WindowsFormsApp
{
    public partial class Form1 : Form
    {
        private Logic logic = new Logic();
        private BindingSource carsBindingSource = new BindingSource();

        private Button[] _rotateButtons;
        public Form1()
        {
            InitializeComponent();
            dgvCars.DataSource = carsBindingSource;
            logic.SeedSampleData();
            _rotateButtons = new[] { btnEdit, btnAdd, btnDelete, btnGroupByCategory };
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            carsBindingSource.DataSource = logic.GetAllCars();
            carsBindingSource.ResetBindings(false);

            double avg = logic.GetAveragePrice();
            lblAveragePrice.Text = $"Средняя цена: {avg:F2} руб/сутки";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();

            if (form2.ShowDialog() == DialogResult.OK)
            {
                logic.AddCar(form2.ResultCar);
                RefreshGrid();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow == null)
            {
                MessageBox.Show("Выберите автомобиль в таблице.");
                return;
            }

            Car selectedCar = (Car)dgvCars.CurrentRow.DataBoundItem;

            Form2 form2 = new Form2(selectedCar);

            if (form2.ShowDialog() == DialogResult.OK)
            {
                logic.UpdateCar(selectedCar.Id, form2.ResultCar);
                RefreshGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow == null)
            {
                MessageBox.Show("Выберите автомобиль в таблице.");
                return;
            }

            Car selectedCar = (Car)dgvCars.CurrentRow.DataBoundItem;

            logic.RemoveCar(selectedCar.Id);
            RefreshGrid();
        }

        private void btnGroupByCategory_Click(object sender, EventArgs e)
        {
            var grouped = logic.GroupByCategory();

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