using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeDirectory.Data.Configurations
{
    public class LocationConfiguration
        : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> entity)
        {
            entity.ToTable("Location");

            entity.HasKey(l => l.LocationId);

            entity.Property(l => l.LocationName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(l => l.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            entity.HasMany(l => l.LocationDepartments)
                .WithOne(ld => ld.Location)
                .HasForeignKey(ld => ld.LocationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
