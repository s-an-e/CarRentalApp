using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Abstractions
{
    public interface ILogicAnalitic
    {
        /// <summary>
        /// БИЗНЕС-ФУНКЦИЯ 1. Считает среднюю цену аренды в сутки по всем автомобилям.
        /// </summary>
        /// <returns>Средняя цена; 0, если список пуст.</returns>
        double GetAveragePrice();
    }
}
