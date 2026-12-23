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
        public virtual string Name { get; set; }

        public virtual double BaseSalary { get; set; }

        public virtual IBankService BankService { get; set; }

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
        public virtual double CalculateSalary()
        {
            if (BankService == null)
            {
                throw new InvalidOperationException("Банк не выбран.");
            }

            return BankService.CalculateSalary(BaseSalary);
        }
    }
}
