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
    public partial class Form2 : Form
    {
        // Свойство, через которое Form1 заберёт введённые данные после закрытия окна
        public Car ResultCar { get; private set; }

        // Конструктор для ДОБАВЛЕНИЯ нового автомобиля (поля пустые)
        public Form2()
        {
            InitializeComponent();
        }

        // Конструктор для РЕДАКТИРОВАНИЯ существующего автомобиля (поля заполнены)
        public Form2(Car existingCar) : this()
        {
            txtBrand.Text = existingCar.Brand;
            cmbCategory.SelectedItem = existingCar.Category;
            txtPrice.Text = existingCar.PricePerDay.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBrand.Text))
            {
                MessageBox.Show("Введите марку.");
                this.DialogResult = DialogResult.None;
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите класс.");
                this.DialogResult = DialogResult.None;
                return;
            }

            if (!double.TryParse(txtPrice.Text, out double price))
            {
                MessageBox.Show("Цена должна быть числом.");
                this.DialogResult = DialogResult.None;
                return;
            }

            ResultCar = new Car
            {
                Brand = txtBrand.Text,
                Category = cmbCategory.SelectedItem.ToString(),
                PricePerDay = price
            };
        }
    }
}