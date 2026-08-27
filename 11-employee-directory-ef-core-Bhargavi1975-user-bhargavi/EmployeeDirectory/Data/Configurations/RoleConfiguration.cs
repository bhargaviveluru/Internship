using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeDirectory.Data.Configurations
{
    public class RoleConfiguration
        : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> entity)
        {
            entity.ToTable("Role");

            entity.HasKey(r => r.RoleId);

            entity.Property(r => r.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            entity.Property(r => r.RoleName)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(r => new
            {
                r.RoleName,
                r.LocationDepartmentId
            })
            .IsUnique();

            entity.HasOne(r => r.LocationDepartment)
                .WithMany(ld => ld.Roles)
                .HasForeignKey(r => r.LocationDepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
