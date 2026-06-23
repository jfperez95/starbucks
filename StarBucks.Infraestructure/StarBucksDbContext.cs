using Microsoft.EntityFrameworkCore;
using Starbucks.Domain;

namespace StarBucks.Infraestructure
{
    public class StarBucksDbContext : DbContext
    {
        public required DbSet<Category> Categories { get; set; }
        public required DbSet<Coffe> Coffes { get; set; }
        public required DbSet<Ingredients> Ingredients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>()
                .HasMany(c => c.Coffes)
                .WithOne(c => c.Category)
                .HasForeignKey(c => c.CategoryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Coffe>()
                .Property(c => c.Price)
                .HasPrecision(10, 2);
        }
    }
}
