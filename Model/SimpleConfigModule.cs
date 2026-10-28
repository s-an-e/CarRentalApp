using Abstractions;
//using DataAccessLayer;
using Ninject.Modules;

namespace Model
{
    /// <summary>
    /// Модуль конфигурации Ninject: связывает интерфейсы с их реализациями.
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Загружает правила привязки зависимостей.
        /// </summary>
        public override void Load()
        {
            // Привязываем IRepository<Car> к EntityRepository<Car>
            Bind<IRepository<Car>>()
                .To<EntityRepository<Car>>()
                .InSingletonScope(); // Создастся один экземпляр на всё приложение
        }
    }
}
