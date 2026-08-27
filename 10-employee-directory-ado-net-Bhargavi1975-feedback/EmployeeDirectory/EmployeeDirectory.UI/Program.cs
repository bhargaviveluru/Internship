using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.BLL.Services;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.DAL.Repositories;
using EmployeeDirectory.UI.Menu;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
namespace EmployeeDirectory.UI
{
    class Program
    {
        static void Main(string[] args)
        {

            ServiceCollection services = new ServiceCollection();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddSingleton<IEmployeeRepository, SqlEmployeeRepository>();
            services.AddSingleton<IRoleRepository, SqlRoleRepository>();
            services.AddSingleton<IDepartmentRepository, SqlDepartmentRepository>();
            services.AddSingleton<ILocationRepository, SqlLocationRepository>();
            services.AddSingleton<IProjectRepository, SqlProjectRepositoryRepository>();
            services.AddSingleton<IEmployeeRoleRepository, SqlEmployeeRoleRepository>();
            services.AddSingleton<IEmployeeProjectRepository, SqlEmployeeProjectRepository>();
            services.AddSingleton<ILocationDepartmentRepository, SqlLocationDepartmentRepository>();
            services.AddSingleton<IEmployeeService, EmployeeService>();
            services.AddSingleton<IRoleService, RoleService>();
            services.AddSingleton<IDepartmentService, DepartmentService>();
            services.AddSingleton<ILocationService, LocationService>();
            services.AddSingleton<IProjectService, ProjectService>();
            services.AddSingleton<IEmployeeRoleService, EmployeeRoleService>();
            services.AddSingleton<IEmployeeProjectService, EmployeeProjectService>();
            services.AddSingleton<ILocationDepartmentService, LocationDepartmentService>();
            services.AddSingleton<EmployeeMenu>();
            services.AddSingleton<RolesMenu>();
            services.AddSingleton<MainMenu>();
            ServiceProvider provider = services.BuildServiceProvider();
            MainMenu mainMenu = provider.GetRequiredService<MainMenu>();
            mainMenu.Show();
        }
    }


}