
using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChemResearchHub.Infrastructure.Persistence.Configurations;

public sealed class LaboratoryRequestHistoryConfiguration
    : IEntityTypeConfiguration<LaboratoryRequestHistory>
{
    public void Configure(
        EntityTypeBuilder<LaboratoryRequestHistory> builder)
    {
        builder.ToTable("LaboratoryRequestHistories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.RequestId)
            .IsRequired();

        builder.Property(x => x.PreviousStatus)
            .HasConversion<int?>()
            .IsRequired(false);

        builder.Property(x => x.NewStatus)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.PerformedByUserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(x => x.Comment)
            .HasMaxLength(2000)
            .IsRequired(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.ModifiedAt)
            .IsRequired(false);

        builder.HasOne(x => x.Request)
            .WithMany()
            .HasForeignKey(x => x.RequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
        {
            x.RequestId,
            x.CreatedAt
        });
    }
}
