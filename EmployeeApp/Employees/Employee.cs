using System;
using EmployeeApp.Banks;

namespace EmployeeApp.Employees
{
    /// <summary>
    /// Базовый класс сотрудника.
    /// Хранит общие данные и рассчитывает зарплату через выбранный банк.
    /// </summary>
    public abstract class Employee
    {
        public string Name { get; set; }

        public double BaseSalary { get; set; }

        public IBankService BankService { get; set; }

        public Employee(IBankService bankService, string name)
        {
            Name = name;
            BankService = bankService;
        }
        
        /// <summary>
        /// Возвращает название должности сотрудника.
        /// В декораторах дополняется сведениями о характеристиках.
        /// </summary>
        /// <returns>Строка с информацией о сотруднике.</returns>
        public abstract string GetInfo();

        /// <summary>
        /// Рассчитывает сумму зарплаты к перечислению
        /// через выбранный банковский сервис.
        /// </summary>
        /// <returns>Зарплата за вычетом комиссии банка.</returns>
        public double CalculateSalary()
        {
            if (BankService == null)
            {
                throw new InvalidOperationException("Банк не выбран.");
            }

            return BankService.CalculateSalary(BaseSalary);
        }
    }
}
