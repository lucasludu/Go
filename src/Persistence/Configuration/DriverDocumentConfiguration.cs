using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class DriverDocumentConfiguration : IEntityTypeConfiguration<DriverDocument>
    {
        public void Configure(EntityTypeBuilder<DriverDocument> builder)
        {
            builder.HasKey(doc => doc.Id);

            builder.Property(doc => doc.Type).IsRequired().HasConversion<int>();
            builder.Property(doc => doc.UpdatedAt).IsRequired();
        }
    }
}
