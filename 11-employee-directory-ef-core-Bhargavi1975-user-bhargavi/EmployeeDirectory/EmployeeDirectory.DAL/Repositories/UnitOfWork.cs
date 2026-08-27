using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Data;
using Microsoft.EntityFrameworkCore.Storage;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    private IDbContextTransaction? _transaction;

    public IEmployeeRepository Employees { get; }

    public IEmployeeRoleRepository EmployeeRoles { get; }

    public IEmployeeProjectRepository EmployeeProjects { get; }

    public UnitOfWork(
        AppDbContext context,
        IEmployeeRepository employeeRepository,
        IEmployeeRoleRepository employeeRoleRepository,
        IEmployeeProjectRepository employeeProjectRepository)
    {
        _context = context;

        Employees = employeeRepository;
        EmployeeRoles = employeeRoleRepository;
        EmployeeProjects = employeeProjectRepository;
    }

    public int SaveChanges()
    {
        return _context.SaveChanges();
    }
    public void BeginTransaction()
    {
        _transaction = _context.Database.BeginTransaction();
    }

    public void CommitTransaction()
    {
        _transaction?.Commit();
        _transaction?.Dispose();
        _transaction = null;
    }

    public void RollbackTransaction()
    {
        _transaction?.Rollback();
        _transaction?.Dispose();
        _transaction = null;
    }
}

