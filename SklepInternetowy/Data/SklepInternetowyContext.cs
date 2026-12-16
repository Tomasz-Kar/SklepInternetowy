using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SklepInternetowy.Data;

public class SklepInternetowyContext(DbContextOptions<SklepInternetowyContext> options) : IdentityDbContext<SklepInternetowy.Data.ApplicationUser>(options)
{
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfiguration(new ApplicationUserEntityConfiguration());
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
