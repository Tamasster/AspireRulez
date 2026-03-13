using Microsoft.EntityFrameworkCore;

namespace jumpstart.ApiService;

public class Counter
{
    public int Id { get; set; }
    public int Value { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class CounterDbContext(DbContextOptions<CounterDbContext> options) : DbContext(options)
{
    public DbSet<Counter> Counters => Set<Counter>();
}
