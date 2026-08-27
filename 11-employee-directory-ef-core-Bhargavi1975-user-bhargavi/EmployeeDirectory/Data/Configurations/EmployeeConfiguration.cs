using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeDirectory.Data.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> entity)
        {
            entity.ToTable("Employee");

            entity.HasKey(e => e.EmployeeNumber);

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.EmployeeNumber)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.DOB)
                .IsRequired();

            entity.Property(e => e.JoiningDate)
                .IsRequired();

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false)
                .IsRequired();

            entity.HasIndex(e => e.Email)
                .IsUnique();

            entity.HasIndex(e => e.ManagerId);

            entity.Property(e => e.MobileNumber)
                .HasMaxLength(15)
                .IsRequired();

            entity.Property(e => e.ManagerId)
                .HasMaxLength(20);

            entity.HasOne(e => e.Manager)
                .WithMany(e => e.Subordinates)
                .HasForeignKey(e => e.ManagerId)
                .HasPrincipalKey(e => e.EmployeeNumber)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
