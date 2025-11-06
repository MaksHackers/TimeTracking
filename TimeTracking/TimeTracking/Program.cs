using TimeTracking.Repositories;
using TimeTracking.Repositories.Implementations;
using Unity;

namespace TimeTracking
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(CreateUnityContainer().Resolve<FormTimeTracking>());
        }

        private static IUnityContainer CreateUnityContainer()
        {
            var container = new UnityContainer();

            container.RegisterType<IEmployeeRepository, EmployeeRepository>();
            container.RegisterType<IPositionRepository, PositionRepository>();
            container.RegisterType<IProjectRepository, ProjectRepository>();
            container.RegisterType<IContractRepository, ContractRepository>();
            container.RegisterType<ITimeEntryRepository, TimeEntryRepository>();

            return container;
        }
    }
}