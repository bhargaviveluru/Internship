using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeDirectory.Data.Configurations
{
    public class DepartmentConfiguration
        : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> entity)
        {
            entity.ToTable("Department");

            entity.HasKey(d => d.DepartmentId);

            entity.Property(d => d.DepartmentName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(d => d.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            entity.HasMany(d => d.LocationDepartments)
                .WithOne(ld => ld.Department)
                .HasForeignKey(ld => ld.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
