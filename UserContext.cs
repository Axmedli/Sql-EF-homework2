using Microsoft.EntityFrameworkCore;

public class UserContext : DbContext
{
    public static string? ConnectionString { get; set; }
    public DbSet<User> Users { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(ConnectionString);
    }
}
