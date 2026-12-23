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
        public EmployeeDecorator(Employee employee, IBankService bankService, string name) : base(bankService, name)
        {
            Employee = employee;
            Name = employee.Name;
            BaseSalary = employee.BaseSalary;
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
