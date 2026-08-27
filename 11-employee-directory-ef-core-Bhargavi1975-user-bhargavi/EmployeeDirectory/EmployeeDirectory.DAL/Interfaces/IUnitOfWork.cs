namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IUnitOfWork
    {
        IEmployeeRepository Employees { get; }

        IEmployeeRoleRepository EmployeeRoles { get; }

        IEmployeeProjectRepository EmployeeProjects { get; }

        int SaveChanges();

        void BeginTransaction();

        void CommitTransaction();

        void RollbackTransaction();
    }
}