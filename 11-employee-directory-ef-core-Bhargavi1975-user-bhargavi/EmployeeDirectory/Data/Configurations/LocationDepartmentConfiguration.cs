using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeDirectory.Data.Configurations
{
    public class LocationDepartmentConfiguration
        : IEntityTypeConfiguration<LocationDepartment>
    {
        public void Configure(
            EntityTypeBuilder<LocationDepartment> entity)
        {
            entity.ToTable("LocationDepartment");

            entity.HasKey(ld => ld.LocationDepartmentId);

            entity.Property(ld => ld.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            entity.HasIndex(ld => new
            {
                ld.LocationId,
                ld.DepartmentId
            })
            .IsUnique();
        }
    }
}
