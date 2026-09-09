using Microsoft.EntityFrameworkCore;
using Starbucks.Domain;

namespace StarBucks.Infraestructure
{
    public class StarBucksDbContext(DbContextOptions options) : DbContext(options)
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

            modelBuilder.Entity<Coffe>()
                .HasMany(ing => ing.Ingredients)
                .WithMany(i => i.Coffes)
                .UsingEntity<CoffeIngredient>(
                    j => j
                        .HasOne(ci => ci.Ingredient)
                        .WithMany(i => i.CoffeIngredients)
                        .HasForeignKey(ci => ci.IngredientId),
                    j => j
                        .HasOne(p => p.Coffe)
                        .WithMany(c => c.CoffeIngredients)
                        .HasForeignKey(ci => ci.CoffeId),
                    j =>
                    {
                        j.HasKey(t => new { t.CoffeId, t.IngredientId });
                    }
                );

            modelBuilder.Entity<Category>().HasData(GetCategories());
        }

        private IEnumerable<Category> GetCategories()
        {
            return Enum.GetValues<CategoryEnum>().Select(p => Category.Create((int)p));
        }
    }
}
