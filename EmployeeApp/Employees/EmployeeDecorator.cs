using System;
using EmployeeApp.Banks;

namespace EmployeeApp.Employees
{
    /// <summary>
    /// Базовый класс декоратора сотрудника.
    /// Хранит оборачиваемый объект и делегирует ему данные,
    /// получение информации и расчёт зарплаты.
    /// </summary>
    public abstract class EmployeeDecorator : Employee
    {
        public Employee Employee { get; }

        /// <summary>
        /// Создаёт декоратор для указанного сотрудника.
        /// </summary>
        /// <param name="employee">Сотрудник, которого оборачивает декоратор.</param>
        protected EmployeeDecorator(Employee employee)
        {
            Employee = employee ??
                throw new ArgumentNullException(nameof(employee));
        }

        public override string Name
        {
            get { return Employee.Name; }
            set { Employee.Name = value; }
        }

        public override double BaseSalary
        {
            get { return Employee.BaseSalary; }
            set { Employee.BaseSalary = value; }
        }

        public override IBankService BankService
        {
            get { return Employee.BankService; }
            set { Employee.BankService = value; }
        }

        /// <summary>
        /// Возвращает информацию оборачиваемого сотрудника.
        /// </summary>
        /// <returns>Строка, полученная от оборачиваемого объекта.</returns>
        public override string GetInfo()
        {
            return Employee.GetInfo();
        }

        /// <summary>
        /// Делегирует расчёт зарплаты оборачиваемому сотруднику.
        /// </summary>
        /// <returns>Зарплата за вычетом комиссии банка.</returns>
        public override double CalculateSalary()
        {
            return Employee.CalculateSalary();
        }
    }
}
