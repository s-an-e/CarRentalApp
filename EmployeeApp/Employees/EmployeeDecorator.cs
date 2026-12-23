using System;

namespace EmployeeApp.Employees
{
    /// <summary>
    /// Базовый класс декоратора сотрудника.
    /// Хранит оборачиваемый объект и делегирует ему получение информации.
    /// </summary>
    public abstract class EmployeeDecorator : Employee
    {
        public Employee Employee { get; }

        /// <summary>
        /// Создаёт декоратор для указанного сотрудника
        /// и переносит его основные данные.
        /// </summary>
        /// <param name="employee">Сотрудник, которого оборачивает декоратор.</param>
        protected EmployeeDecorator(Employee employee)
        {
            Employee = employee ??
                throw new ArgumentNullException(nameof(employee));

            Name = employee.Name;
            BaseSalary = employee.BaseSalary;
            BankService = employee.BankService;
        }

        /// <summary>
        /// Возвращает информацию оборачиваемого сотрудника.
        /// </summary>
        /// <returns>Строка, полученная от оборачиваемого объекта.</returns>
        public override string GetInfo()
        {
            return Employee.GetInfo();
        }
    }
}
