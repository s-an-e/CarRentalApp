namespace EmployeeApp.Banks
{
    /// <summary>
    /// Интерфейс банковского сервиса для расчёта зарплаты.
    /// Задаёт стратегию удержания комиссии.
    /// </summary>
    public interface IBankService
    {
        string Name { get; }

        /// <summary>
        /// Рассчитывает сумму, которая будет перечислена сотруднику
        /// после удержания комиссии банка.
        /// </summary>
        /// <param name="baseSalary">Месячная зарплата сотрудника до удержания.</param>
        /// <returns>Сумма к перечислению после вычета комиссии.</returns>
        double CalculateSalary(double baseSalary);
    }
}
