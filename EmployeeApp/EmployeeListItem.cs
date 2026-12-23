using EmployeeApp.Employees;

namespace EmployeeApp
{
    /// <summary>
    /// Элемент списка сотрудников для отображения в таблице.
    /// Хранит исходные данные для строки и текущий объект с декораторами.
    /// </summary>
    internal sealed class EmployeeListItem
    {
        /// <summary>
        /// Создаёт элемент списка по сотруднику с заполненными данными.
        /// </summary>
        /// <param name="employee">Сотрудник, данные которого нужно отобразить.</param>
        public EmployeeListItem(Employee employee)
        {
            CurrentEmployee = employee;
            Name = employee.Name;
            Position = employee.GetInfo();
            BaseSalary = employee.BaseSalary;
        }

        public string Name { get; }

        public string Position { get; }

        public double BaseSalary { get; }

        public Employee CurrentEmployee { get; set; }

        public bool HasEnglishCertificate { get; set; }

        public bool HasAcademicDegree { get; set; }
    }
}
