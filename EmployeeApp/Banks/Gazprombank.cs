using System;

namespace EmployeeApp.Banks
{
    /// <summary>
    /// Стратегия Газпромбанка для расчёта зарплаты.
    /// Комиссия составляет 1,5 % от месячной зарплаты.
    /// </summary>
    public class Gazprombank : IBankService
    {
        public string Name => "Газпромбанк";

        /// <summary>
        /// Удерживает комиссию 1,5 % и округляет результат до копеек.
        /// </summary>
        /// <param name="baseSalary">Месячная зарплата сотрудника.</param>
        /// <returns>Сумма к перечислению после удержания комиссии.</returns>
        public double CalculateSalary(double baseSalary)
        {
            return Math.Round(baseSalary * 0.985, 2);
        }
    }
}
