using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class TripConfiguration : IEntityTypeConfiguration<Trip>
    {
        public void Configure(EntityTypeBuilder<Trip> builder)
        {
            builder.OwnsOne(t => t.Origin);

            builder.OwnsOne(t => t.Destination);

            builder.Property(t => t.EstimatedPrice).HasPrecision(18, 2);
            builder.Property(t => t.FinalPrice).HasPrecision(18, 2);
        }
    }
}
