using System;

namespace EmployeeApp.Employees
{
    /// <summary>
    /// Декоратор сотрудника, добавляющий сведения об английском языке
    /// на уровне Intermediate и подтверждающем сертификате.
    /// </summary>
    public class IntermediateEnglishSertificate : EmployeeDecorator
    {
        public string ExaminationTitle { get; set; }

        public int YearOfSertificate { get; set; }

        /// <summary>
        /// Создаёт декоратор сертификата для указанного сотрудника.
        /// </summary>
        /// <param name="employee">Сотрудник, которому добавляется характеристика.</param>
        /// <param name="examinationTitle">Наименование сертификата.</param>
        /// <param name="yearOfSertificate">Год выдачи сертификата.</param>
        public IntermediateEnglishSertificate(
            Employee employee,
            string examinationTitle,
            int yearOfSertificate)
            : base(employee)
        {
            ExaminationTitle = examinationTitle;
            YearOfSertificate = yearOfSertificate;
        }

        /// <summary>
        /// Возвращает информацию сотрудника с добавленным блоком
        /// об уровне английского языка и сертификате.
        /// </summary>
        /// <returns>Многострочная строка с информацией о сотруднике.</returns>
        public override string GetInfo()
        {
            return $"{Employee.GetInfo()}{Environment.NewLine}{Environment.NewLine}" +
                   $"Английский язык: Intermediate{Environment.NewLine}" +
                   $"Наименование сертификата: {ExaminationTitle}{Environment.NewLine}" +
                   $"Год выдачи сертификата: {YearOfSertificate}";
        }
    }
}
