using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeDirectory.Data.Configurations
{
    public class EmployeeRoleConfiguration
        : IEntityTypeConfiguration<EmployeeRole>
    {
        public void Configure(EntityTypeBuilder<EmployeeRole> entity)
        {
            entity.ToTable("EmployeeRole");

            entity.HasKey(er => er.EmployeeRoleId);

            entity.Property(er => er.AssignedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            entity.HasIndex(er => er.EmployeeNumber)
                .IsUnique();

            entity.HasOne(er => er.Employee)
                .WithMany(e => e.EmployeeRoles)
                .HasForeignKey(er => er.EmployeeNumber)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(er => er.Role)
                .WithMany(r => r.EmployeeRoles)
                .HasForeignKey(er => er.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
