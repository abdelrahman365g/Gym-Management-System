using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations;

public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(x => x.Name).HasColumnType("nvarchar").HasMaxLength(100);
        builder.Property(x => x.Email).HasColumnType("nvarchar").HasMaxLength(100);
        builder.Property(x => x.Phone).HasColumnType("nvarchar").HasMaxLength(11);

        builder.ComplexProperty(x => x.Address);

        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Phone).IsUnique();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("GymUser_EmailCheck", "Email Like '_%@_%._%' ");
            t.HasCheckConstraint("GymUser_PhoneCheck",
                " Len(Phone) = 11 AND (Phone Like '010%' OR Phone Like '011%' OR Phone Like '012%' OR Phone Like '015%')");
        });
    }
}