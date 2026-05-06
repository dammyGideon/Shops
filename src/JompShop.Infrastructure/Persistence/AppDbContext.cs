using JompShop.Application.Interfaces;
using JompShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace JompShop.Infrastructure.Persistence
{
    public class AppDbContext : DbContext,IAppDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
    }
}
