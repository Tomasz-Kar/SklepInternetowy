using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SklepInternetowy.Models;

namespace SklepInternetowy.Data;

public class SklepInternetowyContext(DbContextOptions<SklepInternetowyContext> options) : IdentityDbContext<SklepInternetowy.Data.ApplicationUser>(options)
{
    public DbSet<BasketItem> BasketItem { get; set; } = default!;
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfiguration(new ApplicationUserEntityConfiguration());
            builder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(10, 2);
        }
        private class ApplicationUserEntityConfiguration
        : IEntityTypeConfiguration<ApplicationUser>
        {
            public void Configure(EntityTypeBuilder<ApplicationUser> builder)
            {
                builder.Property(x => x.Name).HasMaxLength(255);
                builder.Property(x => x.Surename).HasMaxLength(255);
            }
        }
}
