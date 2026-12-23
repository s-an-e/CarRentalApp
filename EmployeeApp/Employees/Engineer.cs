namespace EmployeeApp.Employees
{
    /// <summary>
    /// Сотрудник, занимающий должность инженера.
    /// </summary>
    public class Engineer : Employee
    {
        /// <summary>
        /// Возвращает название должности инженера.
        /// </summary>
        /// <returns>Строка «Инженер».</returns>
        public override string GetInfo()
        {
            return "Инженер";
        }
    }
}
