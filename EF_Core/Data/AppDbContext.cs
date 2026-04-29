using EF_Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EF_Core.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions <AppDbContext> options):base (options)
    {
    }
    public DbSet<Product> products => Set<Product>();
}