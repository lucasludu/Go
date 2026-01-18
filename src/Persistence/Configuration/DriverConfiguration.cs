using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class DriverConfiguration : IEntityTypeConfiguration<Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> builder)
        {
            builder
                .HasKey(d => d.Id);

            builder
                .HasIndex(d => d.Email)
                .IsUnique();
            builder
                .HasIndex(d => new { d.IsAvailable, d.IsApproved });
            builder
                .Property(d => d.FullName)
                .IsRequired()
                .HasMaxLength(200);
            builder
                .Property(d => d.Email)
                .IsRequired()
                .HasMaxLength(200);
            builder
                .Property(d => d.PhoneNumber)
                .HasMaxLength(50);
            builder
                .Property(d => d.RatingAverage)
                .HasDefaultValue(5.0); // Opcional: Los nuevos empiezan con 5 estrellas o 0
            builder
                .Property(d => d.RatingCount)
                .HasDefaultValue(0);
            builder
                .OwnsOne(d => d.CurrentLocation, navigationBuilder =>
            {
                // Nombre de las columnas en la BD
                navigationBuilder
                    .Property(l => l.Latitude)
                    .HasColumnName("CurrentLatitude");
                navigationBuilder
                    .Property(l => l.Longitude)
                    .HasColumnName("CurrentLongitude");
                // Índice espacial dentro del Value Object
                navigationBuilder
                    .HasIndex(l => new { l.Latitude, l.Longitude });
            });
            builder.HasMany(d => d.Vehicles)
                   .WithOne(v => v.Driver)
                   .HasForeignKey(v => v.DriverId)
                   .OnDelete(DeleteBehavior.Cascade); ;
            builder.HasMany(d => d.Documents)
                   .WithOne(doc => doc.Driver)
                   .HasForeignKey(doc => doc.DriverId)
                   .OnDelete(DeleteBehavior.Cascade); 
        }
    }
}
