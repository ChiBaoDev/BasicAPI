using BasicAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicAPI.Data;

public class AppDbContext : DbContext
{
    // Constructor
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {

    }

    // Bảng Products trong database
    public DbSet<Product> Products { get; set; }
}