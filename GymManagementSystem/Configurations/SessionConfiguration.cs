using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations;

public class SessionConfiguration: IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.Property(t => t.CreatedAt).HasDefaultValueSql("GetDate()");
        
        builder.HasOne(t =>t.Trainer).WithMany(t => t.Sessions).HasForeignKey(t => t.TrainerId).OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("SessionCapacityConstraint", "Capacity Between 1 and 25");
            t.HasCheckConstraint("SessionEndDateAfterStartDate", "EndDate > StartDate");
        });
    }
}