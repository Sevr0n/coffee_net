using coffee_net.Models;
using Microsoft.EntityFrameworkCore;

namespace coffee_net.Data
{
    public class CoffeeContext : DbContext
    {
        public CoffeeContext(DbContextOptions<CoffeeContext> options) : base(options) { }

        public DbSet<Coffee> Coffees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Добавить конфигурацию
        }
    }
}
