using EmployeeApp.Employees;

namespace EmployeeApp
{
    /// <summary>
    /// Элемент списка сотрудников для отображения в таблице.
    /// Хранит текущий объект сотрудника с декораторами.
    /// </summary>
    internal sealed class EmployeeListItem
    {
        private readonly string _position;

        /// <summary>
        /// Создаёт элемент списка по сотруднику с заполненными данными.
        /// </summary>
        /// <param name="employee">Сотрудник, данные которого нужно отобразить.</param>
        public EmployeeListItem(Employee employee)
        {
            CurrentEmployee = employee;
            _position = employee.GetInfo();
        }

        public string Name
        {
            get { return CurrentEmployee.Name; }
        }

        public string Position
        {
            get { return _position; }
        }

        public double BaseSalary
        {
            get { return CurrentEmployee.BaseSalary; }
        }

        public Employee CurrentEmployee { get; set; }

        public bool HasEnglishCertificate
        {
            get { return ContainsDecorator<IntermediateEnglishSertificate>(); }
        }

        public bool HasAcademicDegree
        {
            get { return ContainsDecorator<AcademicDegree>(); }
        }

        /// <summary>
        /// Проверяет, есть ли в цепочке декораторов указанный тип.
        /// </summary>
        /// <typeparam name="T">Искомый тип декоратора.</typeparam>
        /// <returns>
        /// <c>true</c>, если декоратор найден; иначе <c>false</c>.
        /// </returns>
        private bool ContainsDecorator<T>() where T : EmployeeDecorator
        {
            Employee employee = CurrentEmployee;
            while (employee != null)
            {
                if (employee is T)
                {
                    return true;
                }

                EmployeeDecorator decorator = employee as EmployeeDecorator;
                employee = decorator?.Employee;
            }

            return false;
        }
    }
}
