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
        public Car ResultCar { get; private set; }

        /// <summary>
        /// Создаёт окно для добавления нового автомобиля
        /// </summary>
        public Form2()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Создаёт окно для редактирования автомобиля
        /// </summary>
        /// <param name="existingCar">Автомобиль</param>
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

        /// <summary>
        /// Проверяет введённые данные
        /// </summary>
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

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtBrand_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}