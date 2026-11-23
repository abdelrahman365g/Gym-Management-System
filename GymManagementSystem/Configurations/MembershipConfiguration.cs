using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations;

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.CreatedAt).HasDefaultValueSql("GetDate()");
        
        builder.HasOne(m => m.Plan).WithMany(p => p.Memberships).HasForeignKey(m => m.PlanId).OnDelete(DeleteBehavior.Restrict);
    }
}