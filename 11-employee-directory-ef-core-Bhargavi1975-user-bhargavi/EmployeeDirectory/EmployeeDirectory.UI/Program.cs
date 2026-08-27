using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.BLL.MappingProfiles;
using EmployeeDirectory.BLL.Services;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.DAL.Repositories;
using EmployeeDirectory.Data;
using EmployeeDirectory.UI.Menu;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace EmployeeDirectory.UI
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var services = new ServiceCollection();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            services.AddSingleton<IConfiguration>(configuration);
            services.AddDbContext<AppDbContext>(options =>
                options
                 .UseLazyLoadingProxies()
                .UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddAutoMapper(typeof(EmployeeMappingProfile).Assembly);
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<IProjectRepository, ProjectRepositoryRepository>();
            services.AddScoped<IEmployeeRoleRepository, EmployeeRoleRepository>();
            services.AddScoped<IEmployeeProjectRepository, EmployeeProjectRepository>();
            services.AddScoped<ILocationDepartmentRepository, LocationDepartmentRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<ILocationService, LocationService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<IEmployeeRoleService, EmployeeRoleService>();
            services.AddScoped<IEmployeeProjectService, EmployeeProjectService>();
            services.AddScoped<ILocationDepartmentService, LocationDepartmentService>();
            services.AddScoped<EmployeeMenu>();
            services.AddScoped<RolesMenu>();
            services.AddScoped<MainMenu>();

            var provider = services.BuildServiceProvider();
            var  mainMenu =  provider.GetRequiredService<MainMenu>();
           
            await mainMenu.Show();

        }
    }
}


