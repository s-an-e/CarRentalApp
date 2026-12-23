namespace EmployeeApp.Employees
{
    /// <summary>
    /// Сотрудник, занимающий должность учёного.
    /// </summary>
    public class Scientist : Employee
    {
        /// <summary>
        /// Возвращает название должности учёного.
        /// </summary>
        /// <returns>Строка «Учёный».</returns>
        public override string GetInfo()
        {
            return "Учёный";
        }
    }
}
