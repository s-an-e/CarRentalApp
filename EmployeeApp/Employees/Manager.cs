namespace EmployeeApp.Employees
{
    /// <summary>
    /// Сотрудник, занимающий должность менеджера.
    /// </summary>
    public class Manager : Employee
    {
        /// <summary>
        /// Возвращает название должности менеджера.
        /// </summary>
        /// <returns>Строка «Менеджер».</returns>
        public override string GetInfo()
        {
            return "Менеджер";
        }
    }
}
