
using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChemResearchHub.Infrastructure.Persistence.Configurations;

public sealed class LaboratoryCreationRequestConfiguration
    : IEntityTypeConfiguration<LaboratoryCreationRequest>
{
    public void Configure(
        EntityTypeBuilder<LaboratoryCreationRequest> builder)
    {
        builder.ToTable("LaboratoryCreationRequests");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.Description)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(x => x.InitialManagerUserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(x => x.RequestedByUserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(x => x.ReviewerUserId)
            .HasMaxLength(450)
            .IsRequired(false);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.LimsLaboratoryId)
            .IsRequired(false);

        builder.Property(x => x.SubmittedAtUtc)
            .IsRequired(false);

        builder.Property(x => x.ReviewedAtUtc)
            .IsRequired(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.ModifiedAt)
            .IsRequired(false);

        builder.Property(x => x.RowVersion)
    .IsRowVersion();

        builder.HasIndex(x => x.Code);

        builder.HasIndex(x => new
        {
            x.RequestedByUserId,
            x.Status
        });

        builder.HasIndex(x => x.LimsLaboratoryId)
            .IsUnique()
            .HasFilter("[LimsLaboratoryId] IS NOT NULL");
    }
}
