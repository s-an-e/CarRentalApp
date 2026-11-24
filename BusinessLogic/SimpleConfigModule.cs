using Abstractions;
using DataAccessLayer;
using Model;
using Ninject.Modules;

namespace BusinessLogic
{
    /// <summary>
    /// Конфигурационный модуль DI-контейнера: задаёт соответствие
    /// «абстракция - реализация» для всех зависимостей приложения
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Регистрирует зависимости. Каждый объект создаётся один раз (Singleton)
        /// </summary>
        public override void Load()
        {
            Bind<IRepository<Car>>().To<EntityRepository<Car>>().InSingletonScope();
            Bind<IGroupingRule<Car>>().To<CategoryGroupingRule>().InSingletonScope();
            Bind<ILogicCRUD<Car>>().To<LogicCRUD>().InSingletonScope();
            Bind<ILogicGroup<Car>>().To<LogicGroup>().InSingletonScope();
            Bind<ILogicAnalitic>().To<LogicAnalitic>().InSingletonScope();
            Bind<ILogic<Car>>().To<Logic>().InSingletonScope();
            Bind<IModel>().To<Logic>().InSingletonScope();
        }
    }
}