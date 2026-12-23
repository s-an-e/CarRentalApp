using System;

namespace EmployeeApp.Banks
{
    /// <summary>
    /// Стратегия Сбербанка для расчёта зарплаты.
    /// Комиссия составляет 1 % от месячной зарплаты.
    /// </summary>
    public class Sberbank : IBankService
    {
        public string Name => "Сбербанк";

        /// <summary>
        /// Удерживает комиссию 1 % и округляет результат до копеек.
        /// </summary>
        /// <param name="baseSalary">Месячная зарплата сотрудника.</param>
        /// <returns>Сумма к перечислению после удержания комиссии.</returns>
        public double CalculateSalary(double baseSalary)
        {
            return Math.Round(baseSalary * 0.99, 2);
        }
    }
}
