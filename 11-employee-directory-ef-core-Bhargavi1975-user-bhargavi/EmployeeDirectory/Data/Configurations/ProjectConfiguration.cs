using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeDirectory.Data.Configurations
{
    public class ProjectConfiguration
        : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> entity)
        {
            entity.ToTable("Project");

            entity.HasKey(p => p.ProjectId);

            entity.Property(p => p.ProjectName)
                .HasMaxLength(150)
                .IsRequired();

         

            entity.Property(p => p.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            entity.HasIndex(p => p.ProjectName)
                .IsUnique();
        }
    }
}
