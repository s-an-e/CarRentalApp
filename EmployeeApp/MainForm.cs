using System;
using System.ComponentModel;
using System.Windows.Forms;
using EmployeeApp.Banks;
using EmployeeApp.Employees;

namespace EmployeeApp
{
    /// <summary>
    /// Главное окно приложения.
    /// Хранит список сотрудников и управляет добавлением характеристик
    /// и выбором банка для расчёта зарплаты.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly BindingList<EmployeeListItem> _employees =
            new BindingList<EmployeeListItem>();
        private readonly IBankService _sberbank = new Sberbank();
        private readonly IBankService _gazprombank = new Gazprombank();
        private EmployeeListItem _selectedEmployee;
        private bool _updatingBank;

        /// <summary>
        /// Создаёт главное окно, заполняет списки должностей и банков
        /// и задаёт начальные значения полей.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            cmbPosition.Items.AddRange(new object[]
            {
                "Инженер",
                "Менеджер",
                "Учёный"
            });
            cmbPosition.SelectedIndex = 0;

            cmbBank.DisplayMember = nameof(IBankService.Name);
            cmbBank.Items.Add(_sberbank);
            cmbBank.Items.Add(_gazprombank);

            numBaseSalary.Minimum = 1;
            numBaseSalary.Maximum = 100000000;
            numBaseSalary.DecimalPlaces = 2;
            numBaseSalary.Increment = 1000;
            numBaseSalary.ThousandsSeparator = true;
            numBaseSalary.Value = 100000;

            int currentYear = DateTime.Today.Year;
            numCertificateYear.Minimum = 1900;
            numCertificateYear.Maximum = currentYear;
            numCertificateYear.Value = currentYear;
            numDefenseYear.Minimum = 1900;
            numDefenseYear.Maximum = currentYear;
            numDefenseYear.Value = currentYear;

            dgvEmployees.DataSource = _employees;
            ShowNoSelection();
        }

        /// <summary>
        /// Создаёт сотрудника выбранной должности по данным формы,
        /// добавляет его в список и делает выбранным.
        /// </summary>
        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (name.Length == 0)
            {
                ShowStatus("Введите ФИО сотрудника.");
                txtName.Focus();
                return;
            }

            string position = cmbPosition.SelectedItem.ToString();
            Employee employee = CreateEmployee(position);
            employee.Name = name;
            employee.BaseSalary = (double)numBaseSalary.Value;
            employee.BankService = _sberbank;

            EmployeeListItem item = new EmployeeListItem(employee);
            _employees.Add(item);
            txtName.Clear();
            SelectEmployee(item);
            ShowStatus("Сотрудник добавлен.");
        }

        /// <summary>
        /// Обновляет карточку сотрудника при выборе строки в таблице.
        /// </summary>
        private void dgvEmployees_SelectionChanged(object sender, EventArgs e)
        {
            _selectedEmployee =
                dgvEmployees.CurrentRow?.DataBoundItem as EmployeeListItem;
            UpdateSelectedEmployee();

            if (_selectedEmployee != null)
            {
                lblStatus.Text = string.Empty;
            }
        }

        /// <summary>
        /// Меняет банковский сервис выбранного сотрудника
        /// и сразу пересчитывает сумму к перечислению.
        /// </summary>
        private void cmbBank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updatingBank || _selectedEmployee == null)
            {
                return;
            }

            IBankService bank = cmbBank.SelectedItem as IBankService;
            if (bank == null)
            {
                return;
            }

            _selectedEmployee.CurrentEmployee.BankService = bank;
            UpdatePayout(_selectedEmployee.CurrentEmployee);
            ShowStatus("Банк изменён: " + bank.Name + ".");
        }

        /// <summary>
        /// Оборачивает выбранного сотрудника декоратором
        /// <see cref="IntermediateEnglishSertificate"/>.
        /// </summary>
        private void btnAddEnglish_Click(object sender, EventArgs e)
        {
            if (!EnsureEmployeeSelected())
            {
                return;
            }

            string title = txtExaminationTitle.Text.Trim();
            if (title.Length == 0)
            {
                ShowStatus("Введите наименование сертификата.");
                txtExaminationTitle.Focus();
                return;
            }

            _selectedEmployee.CurrentEmployee =
                new IntermediateEnglishSertificate(
                    _selectedEmployee.CurrentEmployee,
                    title,
                    (int)numCertificateYear.Value);

            _selectedEmployee.HasEnglishCertificate = true;
            txtExaminationTitle.Clear();
            UpdateSelectedEmployee();
            ShowStatus("Сертификат добавлен.");
        }

        /// <summary>
        /// Оборачивает выбранного сотрудника декоратором
        /// <see cref="AcademicDegree"/>.
        /// </summary>
        private void btnAddAcademicDegree_Click(object sender, EventArgs e)
        {
            if (!EnsureEmployeeSelected())
            {
                return;
            }

            string scienceArea = txtScienceArea.Text.Trim();
            if (scienceArea.Length == 0)
            {
                ShowStatus("Введите область наук.");
                txtScienceArea.Focus();
                return;
            }

            string dissertationTitle = txtDissertationTitle.Text.Trim();
            if (dissertationTitle.Length == 0)
            {
                ShowStatus("Введите тему диссертационной работы.");
                txtDissertationTitle.Focus();
                return;
            }

            _selectedEmployee.CurrentEmployee =
                new AcademicDegree(
                    _selectedEmployee.CurrentEmployee,
                    dissertationTitle,
                    scienceArea,
                    (int)numDefenseYear.Value);

            _selectedEmployee.HasAcademicDegree = true;
            txtScienceArea.Clear();
            txtDissertationTitle.Clear();
            UpdateSelectedEmployee();
            ShowStatus("Учёная степень добавлена.");
        }

        /// <summary>
        /// Создаёт экземпляр класса, соответствующего выбранной должности.
        /// </summary>
        /// <param name="position">Название должности из списка.</param>
        /// <returns>
        /// Объект одного из классов: <see cref="Engineer"/>,
        /// <see cref="Manager"/> или <see cref="Scientist"/>.
        /// </returns>
        private static Employee CreateEmployee(string position)
        {
            switch (position)
            {
                case "Инженер":
                    return new Engineer();
                case "Менеджер":
                    return new Manager();
                case "Учёный":
                    return new Scientist();
                default:
                    throw new ArgumentException("Неизвестная должность.");
            }
        }

        /// <summary>
        /// Выделяет элемент в таблице и обновляет карточку сотрудника.
        /// </summary>
        /// <param name="item">Элемент списка, который нужно выбрать.</param>
        private void SelectEmployee(EmployeeListItem item)
        {
            int index = _employees.IndexOf(item);
            if (index < 0)
            {
                return;
            }

            dgvEmployees.ClearSelection();
            dgvEmployees.CurrentCell = dgvEmployees.Rows[index].Cells[0];
            dgvEmployees.Rows[index].Selected = true;
            _selectedEmployee = item;
            UpdateSelectedEmployee();
        }

        /// <summary>
        /// Отображает данные выбранного сотрудника, результат <c>GetInfo()</c>,
        /// сумму к перечислению и доступность характеристик.
        /// </summary>
        private void UpdateSelectedEmployee()
        {
            if (_selectedEmployee == null)
            {
                ShowNoSelection();
                return;
            }

            Employee employee = _selectedEmployee.CurrentEmployee;

            lblSelectedName.Text = employee.Name;
            lblSelectedRole.Text = "Должность: " + _selectedEmployee.Position;
            lblBaseSalary.Text =
                "Месячный оклад: " + employee.BaseSalary.ToString("N2") + " руб.";

            _updatingBank = true;
            cmbBank.Enabled = true;
            cmbBank.SelectedItem = employee.BankService;
            _updatingBank = false;

            txtInfo.Text = employee.GetInfo();
            UpdatePayout(employee);

            bool hasEnglish = _selectedEmployee.HasEnglishCertificate;
            groupEnglish.Enabled = !hasEnglish;
            btnAddEnglish.Text = hasEnglish
                ? "Сертификат добавлен"
                : "Добавить сертификат";

            bool hasAcademicDegree = _selectedEmployee.HasAcademicDegree;
            groupAcademicDegree.Enabled = !hasAcademicDegree;
            btnAddAcademicDegree.Text = hasAcademicDegree
                ? "Учёная степень добавлена"
                : "Добавить учёную степень";
        }

        /// <summary>
        /// Сбрасывает карточку сотрудника и блокирует поля характеристик,
        /// пока сотрудник не выбран.
        /// </summary>
        private void ShowNoSelection()
        {
            lblSelectedName.Text = "Сотрудник не выбран";
            lblSelectedRole.Text = "Выберите сотрудника в списке слева.";
            lblBaseSalary.Text = "Месячный оклад: —";

            _updatingBank = true;
            cmbBank.SelectedIndex = -1;
            cmbBank.Enabled = false;
            _updatingBank = false;

            txtInfo.Text = "Здесь появится информация о сотруднике.";
            lblPayout.Text = "К перечислению: —";

            groupEnglish.Enabled = false;
            btnAddEnglish.Text = "Добавить сертификат";
            groupAcademicDegree.Enabled = false;
            btnAddAcademicDegree.Text = "Добавить учёную степень";
        }

        /// <summary>
        /// Рассчитывает и показывает сумму к перечислению и комиссию банка.
        /// </summary>
        /// <param name="employee">Сотрудник с выбранным банковским сервисом.</param>
        private void UpdatePayout(Employee employee)
        {
            double payout = employee.CalculateSalary();
            double commission = employee.BaseSalary - payout;
            lblPayout.Text =
                "К перечислению: " + payout.ToString("N2") + " руб.      " +
                "Комиссия: " + commission.ToString("N2") + " руб.";
        }

        /// <summary>
        /// Проверяет, выбран ли сотрудник в таблице.
        /// Если нет, выводит подсказку в строке состояния.
        /// </summary>
        /// <returns>
        /// <c>true</c>, если сотрудник выбран; иначе <c>false</c>.
        /// </returns>
        private bool EnsureEmployeeSelected()
        {
            if (_selectedEmployee != null)
            {
                return true;
            }

            ShowStatus("Сначала выберите сотрудника.");
            return false;
        }

        /// <summary>
        /// Выводит сообщение пользователю в строке состояния.
        /// </summary>
        /// <param name="message">Текст сообщения об операции или ошибке.</param>
        private void ShowStatus(string message)
        {
            lblStatus.Text = message;
        }
    }
}
