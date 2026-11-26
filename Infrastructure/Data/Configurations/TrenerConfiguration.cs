using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class TrenerConfiguration : IEntityTypeConfiguration<Trener>
    {
        public void Configure(EntityTypeBuilder<Trener> builder)
        {
            builder.Property(t => t.Specijalnost).IsRequired().HasMaxLength(100);
        }
    }
}