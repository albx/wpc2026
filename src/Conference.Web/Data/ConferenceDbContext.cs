using Microsoft.EntityFrameworkCore;

namespace Conference.Web.Data;

public class ConferenceDbContext(DbContextOptions<ConferenceDbContext> options) : DbContext(options)
{
    public DbSet<Talk> Talks => Set<Talk>();
    public DbSet<Speaker> Speakers => Set<Speaker>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Speaker>().HasData(SeedData.Speakers);
        modelBuilder.Entity<Talk>().HasData(SeedData.Talks);
        modelBuilder.Entity<Feedback>().HasData(SeedData.Feedbacks);
    }
}
