using Microsoft.EntityFrameworkCore;
using final_api.Models;

namespace final_api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }

public DbSet<RegisterModel> RegisterModel { get; set; }
}
