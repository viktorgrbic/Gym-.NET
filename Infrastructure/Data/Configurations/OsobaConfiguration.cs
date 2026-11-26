using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data.Configurations
{
    public class OsobaConfiguration : IEntityTypeConfiguration<Osoba>
    {
        public void Configure(EntityTypeBuilder<Osoba> builder)
        {
            builder.ToTable("Osobe");
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Ime).IsRequired().HasMaxLength(50);
            builder.Property(o => o.Prezime).IsRequired().HasMaxLength(50);
            builder.Property(o => o.Email).IsRequired().HasMaxLength(100);
            builder.HasIndex(o => o.Email).IsUnique();

            // TPH: jedna tabela, kolona "Tip" razlikuje trenera od člana
            builder.HasDiscriminator<string>("Tip")
                   .HasValue<Trener>("Trener")
                   .HasValue<Clan>("Clan");
        }
    }
}
