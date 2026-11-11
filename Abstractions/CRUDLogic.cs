using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Abstractions
{
    public interface CRUDLogic
    {
        /// <summary>
        /// Добавляет автомобиль в хранилище.
        /// </summary>
        /// <param name="car">Автомобиль, который нужно добавить.</param>
        void AddCar(IDomainObject car);
    }
}
