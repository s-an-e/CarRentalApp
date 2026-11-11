using Abstractions;
using DataAccessLayer;
using Model;
using Ninject.Modules;

namespace BusinessLogic
{
    /// <summary>
    /// Конфигурационный модуль DI-контейнера: задаёт соответствие
    /// «абстракция - реализация» для всех репозиториев приложения
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Регистрирует зависимости. Репозиторий создаётся один раз (Singleton)
        /// </summary>
        public override void Load()
        {
            Bind<IRepository<Car>>().To<EntityRepository<Car>>().InSingletonScope();
            Bind<ILogic>().To<Logic>().InSingletonScope();
            Bind<IGroupingRule>().To<CategoryGroupingRule>().InSingletonScope();
        }
    }

}