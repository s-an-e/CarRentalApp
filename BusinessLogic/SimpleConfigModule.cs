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
            Bind<IGroupingRule<Car>>().To<CategoryGroupingRule>().InSingletonScope();
            Bind<ILogicGroup<Car>>().To<LogicGroup>().InSingletonScope();
            Bind<ILogicAnalitic>().To<LogicAnalitic>().InSingletonScope();
            Bind<ILogic<Car>>().To<Logic>().InSingletonScope();
        }
    }

}