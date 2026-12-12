using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class InventoryIndexViewModel
{
    public IReadOnlyCollection<InventoryItemViewModel> Items { get; set; } = [];
    public IReadOnlyCollection<LaboratoryListItemViewModel> Laboratories { get; set; } = [];
    public Guid? LaboratoryId { get; set; }
    public string? Status { get; set; }
    public string? Type { get; set; }
    public string? ErrorMessage { get; set; }

    public int TotalCount => Items.Count;
}

public sealed class InventoryItemViewModel
{
    public Guid Id { get; set; }
    public Guid LaboratoryId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? CasNumber { get; set; }
    public string? ChemicalFormula { get; set; }
    public string? MolecularWeight { get; set; }
    public string? HazardClassification { get; set; }
    public string? SafetyDataSheetReference { get; set; }
    public string DefaultUnit { get; set; } = string.Empty;
    public decimal MinimumStockLevel { get; set; }
    public decimal TotalAvailableQuantity { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public sealed class InventoryLotViewModel
{
    public Guid Id { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public string? Supplier { get; set; }
    public string? Manufacturer { get; set; }
    public decimal InitialQuantity { get; set; }
    public decimal AvailableQuantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal? MinimumStockLevel { get; set; }
    public DateOnly? ManufactureDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public string? StorageLocation { get; set; }
    public string? StorageConditions { get; set; }
    public string? CertificateOfAnalysisNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset ReceivedAt { get; set; }

    public bool IsExpired =>
        ExpiryDate.HasValue && ExpiryDate.Value < DateOnly.FromDateTime(DateTime.UtcNow);
}

public sealed class InventoryMovementViewModel
{
    public Guid Id { get; set; }
    public Guid LotId { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal BalanceAfterMovement { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string PerformedByUserId { get; set; } = string.Empty;
    public Guid? ExperimentId { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
}

public sealed class InventoryDetailsViewModel
{
    public InventoryItemViewModel Item { get; set; } = new();
    public IReadOnlyCollection<InventoryLotViewModel> Lots { get; set; } = [];
    public IReadOnlyCollection<InventoryMovementViewModel> Movements { get; set; } = [];
}

public sealed class CreateInventoryItemViewModel
{
    [Required]
    public Guid LaboratoryId { get; set; }

    [Required, StringLength(50)]
    public string ItemCode { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    public string Type { get; set; } = "chemical";

    [StringLength(50)]
    public string? CasNumber { get; set; }

    [StringLength(200)]
    public string? ChemicalFormula { get; set; }

    [StringLength(50)]
    public string? MolecularWeight { get; set; }

    [StringLength(500)]
    public string? HazardClassification { get; set; }

    [StringLength(1000)]
    public string? SafetyDataSheetReference { get; set; }

    [Required, StringLength(30)]
    public string DefaultUnit { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "999999999")]
    public decimal MinimumStockLevel { get; set; }

    public IReadOnlyCollection<LaboratoryListItemViewModel> AvailableLaboratories { get; set; } = [];
}

public sealed class UpdateInventoryItemViewModel
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    public string Type { get; set; } = "chemical";

    [StringLength(50)]
    public string? CasNumber { get; set; }

    [StringLength(200)]
    public string? ChemicalFormula { get; set; }

    [StringLength(50)]
    public string? MolecularWeight { get; set; }

    [StringLength(500)]
    public string? HazardClassification { get; set; }

    [StringLength(1000)]
    public string? SafetyDataSheetReference { get; set; }

    [Required, StringLength(30)]
    public string DefaultUnit { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "999999999")]
    public decimal MinimumStockLevel { get; set; }
}

public sealed class ReceiveInventoryStockViewModel
{
    [Required, StringLength(100)]
    public string LotNumber { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Supplier { get; set; }

    [StringLength(200)]
    public string? Manufacturer { get; set; }

    [Range(typeof(decimal), "0.000001", "999999999")]
    public decimal Quantity { get; set; }

    [Required, StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "999999999")]
    public decimal? MinimumStockLevel { get; set; }

    public DateOnly? ManufactureDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }

    [StringLength(300)]
    public string? StorageLocation { get; set; }

    [StringLength(500)]
    public string? StorageConditions { get; set; }

    [StringLength(100)]
    public string? CertificateOfAnalysisNumber { get; set; }

    [StringLength(100)]
    public string? ReferenceNumber { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }
}

public sealed class InventoryQuantityOperationViewModel
{
    [Required]
    public Guid LotId { get; set; }

    [Range(typeof(decimal), "0.000001", "999999999")]
    public decimal Quantity { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
}

public sealed class AdjustInventoryStockViewModel
{
    [Required]
    public Guid LotId { get; set; }

    [Range(typeof(decimal), "0.000001", "999999999")]
    public decimal Quantity { get; set; }

    public bool Increase { get; set; }

    [Required, StringLength(1000)]
    public string Reason { get; set; } = string.Empty;
}

public sealed class ConsumeInventoryStockViewModel
{
    [Required]
    public Guid LotId { get; set; }

    [Range(typeof(decimal), "0.000001", "999999999")]
    public decimal Quantity { get; set; }

    public Guid? ExperimentId { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }
}

public sealed class DisposeInventoryLotViewModel
{
    [Required]
    public Guid LotId { get; set; }

    [Required, StringLength(1000)]
    public string Reason { get; set; } = string.Empty;
}

