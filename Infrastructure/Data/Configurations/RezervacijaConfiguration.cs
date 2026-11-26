using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data.Configurations
{
    public class RezervacijaConfiguration : IEntityTypeConfiguration<Rezervacija>
    {
        public void Configure(EntityTypeBuilder<Rezervacija> builder)
        {
            // složeni ključ: jedan član može imati samo jedan red po treningu
            builder.HasKey(r => new { r.ClanId, r.TreningId });

            builder.Property(r => r.DatumRezervacije).IsRequired();
            builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

            // M:N Clan <-> Trening, razbijen na dve veze 1:N preko Rezervacije
            builder.HasOne(r => r.Clan)
                   .WithMany(c => c.Rezervacije)
                   .HasForeignKey(r => r.ClanId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Trening)
                   .WithMany(t => t.Rezervacije)
                   .HasForeignKey(r => r.TreningId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
