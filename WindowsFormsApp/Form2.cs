
using System;
using System.Windows.Forms;
using Shared;

namespace WindowsFormsApp
{
    public partial class Form2 : Form
    {
        /// <summary>
        /// Автомобиль, полученный из формы.
        /// </summary>
        public CarDTO ResultCar { get; private set; }

        private int _carId;
        private bool _isEditing;

        /// <summary>
        /// Создаёт окно для добавления нового автомобиля.
        /// </summary>
        public Form2()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Создаёт окно для редактирования автомобиля.
        /// </summary>
        /// <param name="existingCar">Редактируемый автомобиль.</param>
        public Form2(CarDTO existingCar) : this()
        {
            _isEditing = true;
            _carId = existingCar.Id;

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
        /// Проверяет введённые данные и формирует DTO.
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

            if (_isEditing)
            {
                ResultCar = new CarDTO(
                    _carId,
                    txtBrand.Text,
                    cmbCategory.SelectedItem.ToString(),
                    price);
            }
            else
            {
                ResultCar = new CarDTO(
                    txtBrand.Text,
                    cmbCategory.SelectedItem.ToString(),
                    price);
            }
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
