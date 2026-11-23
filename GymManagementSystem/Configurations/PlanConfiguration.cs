using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("GetDate()");
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("PlanDurationCheck", "DurationDays Between 1 AND 365");
        });
    }
}