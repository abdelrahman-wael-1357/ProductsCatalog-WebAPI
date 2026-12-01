using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using WebAPI_Project.Data.Config;

namespace WebAPI_Project.Data
{
    public class ITIContext : IdentityDbContext<ApplicationUser>
    {
        public ITIContext(DbContextOptions<ITIContext> options)
            : base(options)
        {
            
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductConfig).Assembly);
        }
    }
}
