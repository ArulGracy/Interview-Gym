using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProIdentity.Domain.Entities;

namespace ProIdentity.Infrastructure.Data.Configurations
{
    public class DocumentConfig : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.FileName)
                   .IsRequired();

            builder.Property(x => x.FilePath)
                   .IsRequired();
        }
    }
}
