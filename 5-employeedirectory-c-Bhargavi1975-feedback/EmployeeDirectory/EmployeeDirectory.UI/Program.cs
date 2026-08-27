using Microsoft.Extensions.DependencyInjection;
using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.BLL.Services;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.DAL.Repositories;
using EmployeeDirectory.UI.Menus;

namespace EmployeeDirectory.UI
{
    class Program
    {
        static void Main()
        {
            var services = new ServiceCollection();

            services.AddSingleton<IEmployeeRepository, EmployeeRepository>();
            services.AddSingleton<IRoleRepository, RoleRepository>();
            services.AddSingleton<ILocationRepository, LocationRepository>();
            services.AddSingleton<IDepartmentRepository, DepartmentRepository>();
            services.AddSingleton<IJobTitleRepository, JobTitleRepository>();

            services.AddSingleton<IEmployeeService, EmployeeService>();
            services.AddSingleton<IRoleService, RoleService>();
            services.AddSingleton<ILocationService, LocationService>();
            services.AddSingleton<IDepartmentService, DepartmentService>();
            services.AddSingleton<IJobTitleService, JobTitleService>();

          
            services.AddSingleton<EmployeeMenu>();
            services.AddSingleton<RoleMenu>();
            services.AddSingleton<MainMenu>();

            var provider = services.BuildServiceProvider();

            var mainMenu = provider.GetService<MainMenu>();
            mainMenu!.Show();
        }
    }
}


