using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class TreningConfiguration : IEntityTypeConfiguration<Trening>
    {
        public void Configure(EntityTypeBuilder<Trening> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Naziv).IsRequired().HasMaxLength(100);

            builder.HasOne(t => t.Trener)
                   .WithMany(tr => tr.Treninzi)
                   .HasForeignKey(t => t.TrenerId)
                   .OnDelete(DeleteBehavior.Restrict);//Restrict znači da baza ne dozvoljava brisanje trenera koji ima treninge.
        }
    }
}