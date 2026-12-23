using System;

namespace EmployeeApp.Employees
{
    /// <summary>
    /// Декоратор сотрудника, добавляющий сведения об учёной степени.
    /// </summary>
    public class AcademicDegree : EmployeeDecorator
    {
        public string DissertationTitle { get; set; }

        public int Year { get; set; }

        public string ScienceArea { get; set; }

        /// <summary>
        /// Создаёт декоратор учёной степени для указанного сотрудника.
        /// </summary>
        /// <param name="employee">Сотрудник, которому добавляется характеристика.</param>
        /// <param name="dissertationTitle">Тема диссертационной работы.</param>
        /// <param name="scienceArea">Область наук.</param>
        /// <param name="year">Год защиты.</param>
        public AcademicDegree(
            Employee employee,
            IBankService bankService,
            string dissertationTitle,
            string scienceArea,
            string name,
            int year)
            : base(employee, bankService, name)
        {
            DissertationTitle = dissertationTitle;
            ScienceArea = scienceArea;
            Year = year;
        }

        /// <summary>
        /// Возвращает информацию сотрудника с добавленным блоком
        /// об области наук, теме диссертации и годе защиты.
        /// </summary>
        /// <returns>Многострочная строка с информацией о сотруднике.</returns>
        public override string GetInfo()
        {
            return $"{Employee.GetInfo()}{Environment.NewLine}{Environment.NewLine}" +
                   $"Учёная степень{Environment.NewLine}" +
                   $"Область наук: {ScienceArea}{Environment.NewLine}" +
                   $"Тема диссертационной работы: {DissertationTitle}{Environment.NewLine}" +
                   $"Год защиты: {Year}";
        }
    }
}
