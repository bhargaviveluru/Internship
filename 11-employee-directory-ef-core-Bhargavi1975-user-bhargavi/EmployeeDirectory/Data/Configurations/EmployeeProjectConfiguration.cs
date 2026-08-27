using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeDirectory.Data.Configurations
{
    public class EmployeeProjectConfiguration
        : IEntityTypeConfiguration<EmployeeProject>
    {
        public void Configure(EntityTypeBuilder<EmployeeProject> entity)
        {
            entity.ToTable("EmployeeProject");

            entity.HasKey(ep => ep.EmployeeProjectId);

            entity.Property(ep => ep.AssignedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            entity.HasIndex(ep => ep.EmployeeNumber)
                .IsUnique();

            entity.HasOne(ep => ep.Employee)
                .WithMany(e => e.EmployeeProjects)
                .HasForeignKey(ep => ep.EmployeeNumber)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ep => ep.Project)
                .WithMany(p => p.EmployeeProjects)
                .HasForeignKey(ep => ep.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
