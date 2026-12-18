using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sandbox.Email.Domain;

namespace Sandbox.Email.Persistence.Configurations;

public sealed class SentEmailConfiguration : IEntityTypeConfiguration<SentEmail>
{
    public void Configure(EntityTypeBuilder<SentEmail> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Recipient)
            .HasMaxLength(SentEmail.MaxRecipientLength);

        builder.HasIndex(x => x.SentAt);
    }
}
