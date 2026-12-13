using System.Reflection;
using GymManagementSystem.Entities;
using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Context;

public class GymDbContext : IdentityDbContext<ApplicationUser>
{
    #region DbSets

    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Session> Sessions { get; set; }

    #endregion

    public GymDbContext(DbContextOptions options) : base(options)
    {
    }

    // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // {
    //     IConfiguration config = new ConfigurationBuilder()
    //         .AddUserSecrets<GymDbContext>()
    //         .Build();
    //
    //     string? connectionString = config["DefaultConnection"];
    //
    //     if (string.IsNullOrWhiteSpace(connectionString))
    //     {
    //         throw new InvalidOperationException(
    //             "Connection string not found. Run: dotnet user-secrets set \"DefaultConnection\" \"<your connection string>\"");
    //     }
    //
    //     optionsBuilder.UseSqlServer(connectionString);
    // }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); 
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}