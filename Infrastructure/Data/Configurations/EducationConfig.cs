using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProIdentity.Domain.Entities;

namespace ProIdentity.Infrastructure.Data.Configurations
{
    public class EducationConfig : IEntityTypeConfiguration<Education>
    {
        public void Configure(EntityTypeBuilder<Education> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Institution)
                   .HasMaxLength(150);

            builder.Property(x => x.Degree)
                   .HasMaxLength(100);
        }
    }
}
