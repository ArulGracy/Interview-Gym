using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProIdentity.Domain.Entities;

namespace ProIdentity.Infrastructure.Data.Configurations
{
    public class CandidateConfig : IEntityTypeConfiguration<Candidate>
    {
        public void Configure(EntityTypeBuilder<Candidate> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.Email)
                   .IsRequired();

            builder.HasIndex(x => x.Email).IsUnique();

            builder.HasMany(x => x.Educations)
                   .WithOne(e => e.Candidate)
                   .HasForeignKey(e => e.CandidateId);

            builder.HasMany(x => x.Documents)
                   .WithOne(d => d.Candidate)
                   .HasForeignKey(d => d.CandidateId);
        }
    }
}
