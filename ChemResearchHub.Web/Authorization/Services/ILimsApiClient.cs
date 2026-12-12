using ChemResearchHub.Web.Models.Lims;

namespace ChemResearchHub.Web.Authorization.Services;

public interface ILimsApiClient
{
    Task<IReadOnlyCollection<LaboratoryListItemViewModel>> GetLaboratoriesAsync(
        CancellationToken cancellationToken = default);

    Task CreateLaboratoryAsync(
        CreateLaboratoryViewModel model,
        CancellationToken cancellationToken = default);

    Task<LaboratoryDetailsViewModel?> GetLaboratoryDetailsAsync(
        Guid laboratoryId,
        CancellationToken cancellationToken = default);

    Task UpdateLaboratoryAsync(
        Guid laboratoryId,
        EditLaboratoryViewModel model,
        CancellationToken cancellationToken = default);

    Task AddLaboratoryMemberAsync(
        Guid laboratoryId,
        AddLaboratoryMemberViewModel model,
        CancellationToken cancellationToken = default);

    Task RemoveLaboratoryMemberAsync(
        Guid laboratoryId,
        string userId,
        CancellationToken cancellationToken = default);

    Task ChangeLaboratoryMemberRoleAsync(
        Guid laboratoryId,
        string userId,
        ChangeLaboratoryMemberRoleViewModel model,
        CancellationToken cancellationToken = default);

    Task ChangeLaboratoryStatusAsync(
        Guid laboratoryId,
        ChangeLaboratoryStatusViewModel model,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<SampleViewModel>> GetSamplesByLaboratoryAsync(
        Guid laboratoryId,
        CancellationToken cancellationToken = default);

    Task<SampleViewModel?> GetSampleDetailsAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default);

    Task RegisterSampleAsync(
        RegisterSampleViewModel model,
        CancellationToken cancellationToken = default);

    Task UpdateSampleAsync(
        Guid sampleId,
        UpdateSampleViewModel model,
        CancellationToken cancellationToken = default);

    Task ReceiveSampleAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default);

    Task StartSamplePreparationAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default);

    Task MarkSampleReadyForAnalysisAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default);

    Task StartSampleAnalysisAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default);

    Task CompleteSampleAnalysisAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default);

    Task RejectSampleAsync(
        Guid sampleId,
        RejectSampleViewModel model,
        CancellationToken cancellationToken = default);

    Task AssignSampleAsync(
        Guid sampleId,
        AssignSampleViewModel model,
        CancellationToken cancellationToken = default);

    Task UnassignSampleAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default);

    Task ArchiveSampleAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ExperimentViewModel>> GetExperimentsByLaboratoryAsync(
    Guid laboratoryId,
    CancellationToken cancellationToken = default);

    Task<ExperimentViewModel?> GetExperimentDetailsAsync(
        Guid experimentId,
        CancellationToken cancellationToken = default);

    Task CreateExperimentAsync(
    CreateExperimentViewModel model,
    CancellationToken cancellationToken = default);

    Task UpdateExperimentAsync(
        Guid experimentId,
        UpdateExperimentViewModel model,
        CancellationToken cancellationToken = default);

    Task AssignExperimentAsync(
        Guid experimentId,
        AssignExperimentViewModel model,
        CancellationToken cancellationToken = default);

    Task UnassignExperimentAsync(
        Guid experimentId,
        CancellationToken cancellationToken = default);

    Task StartExperimentAsync(
        Guid experimentId,
        CancellationToken cancellationToken = default);

    Task CompleteExperimentAsync(
        Guid experimentId,
        CancellationToken cancellationToken = default);

    Task CancelExperimentAsync(
        Guid experimentId,
        CancelExperimentViewModel model,
        CancellationToken cancellationToken = default);

    Task ArchiveExperimentAsync(
        Guid experimentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<InstrumentViewModel>> GetInstrumentsByLaboratoryAsync(
    Guid laboratoryId,
    CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ResultViewModel>> GetResultsByLaboratoryAsync(
        Guid laboratoryId,
        CancellationToken cancellationToken = default);

    Task<ResultDetailsViewModel?> GetResultDetailsAsync(
        Guid resultId,
        CancellationToken cancellationToken = default);

    Task CreateResultAsync(
        CreateResultViewModel model,
        CancellationToken cancellationToken = default);

    Task UpdateResultAsync(
        Guid resultId,
        UpdateResultViewModel model,
        CancellationToken cancellationToken = default);

    Task AddResultEntryAsync(
        Guid resultId,
        ResultEntryInputViewModel model,
        CancellationToken cancellationToken = default);

    Task UpdateResultEntryAsync(
        Guid resultId,
        Guid entryId,
        ResultEntryInputViewModel model,
        CancellationToken cancellationToken = default);

    Task RemoveResultEntryAsync(
        Guid resultId,
        Guid entryId,
        CancellationToken cancellationToken = default);

    Task SubmitResultAsync(
        Guid resultId,
        CancellationToken cancellationToken = default);

    Task StartResultReviewAsync(
        Guid resultId,
        CancellationToken cancellationToken = default);

    Task ApproveResultAsync(
        Guid resultId,
        ApproveResultViewModel model,
        CancellationToken cancellationToken = default);

    Task RejectResultAsync(
        Guid resultId,
        RejectResultViewModel model,
        CancellationToken cancellationToken = default);

    Task ReturnResultToDraftAsync(
        Guid resultId,
        CancellationToken cancellationToken = default);

    Task ArchiveResultAsync(
        Guid resultId,
        CancellationToken cancellationToken = default);


    // Sample Requests - Queries

    Task<IReadOnlyCollection<SampleRequestViewModel>>
        GetSampleRequestsByRequesterAsync(
            string userId,
            CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<SampleRequestViewModel>>
        GetSampleRequestsByLaboratoryAsync(
            Guid laboratoryId,
            CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<SampleRequestViewModel>>
        GetPendingSampleRequestsAsync(
            CancellationToken cancellationToken = default);

    Task<SampleRequestViewModel?> GetSampleRequestDetailsAsync(
        Guid requestId,
        CancellationToken cancellationToken = default);

    // Sample Requests - Commands

    Task CreateSampleRequestAsync(
        CreateSampleRequestViewModel model,
        CancellationToken cancellationToken = default);

    Task UpdateSampleRequestAsync(
        Guid requestId,
        UpdateSampleRequestViewModel model,
        CancellationToken cancellationToken = default);

    Task SubmitSampleRequestAsync(
        Guid requestId,
        CancellationToken cancellationToken = default);

    Task StartSampleRequestReviewAsync(
        Guid requestId,
        CancellationToken cancellationToken = default);

    Task ApproveSampleRequestAsync(
        Guid requestId,
        ApproveSampleRequestViewModel model,
        CancellationToken cancellationToken = default);

    Task RejectSampleRequestAsync(
        Guid requestId,
        RejectSampleRequestViewModel model,
        CancellationToken cancellationToken = default);

    Task CancelSampleRequestAsync(
        Guid requestId,
        CancelSampleRequestViewModel model,
        CancellationToken cancellationToken = default);

    Task FulfillSampleRequestAsync(
        Guid requestId,
        Guid sampleId,
        CancellationToken cancellationToken = default);


    Task<InstrumentDetailsViewModel?> GetInstrumentDetailsAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default);

    Task RegisterInstrumentAsync(
        RegisterInstrumentViewModel model,
        CancellationToken cancellationToken = default);

    Task UpdateInstrumentAsync(
        Guid instrumentId,
        UpdateInstrumentViewModel model,
        CancellationToken cancellationToken = default);

    Task MarkInstrumentInUseAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default);

    Task MarkInstrumentAvailableAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default);

    Task ScheduleInstrumentMaintenanceAsync(
        Guid instrumentId,
        ScheduleInstrumentMaintenanceViewModel model,
        string scheduledByUserId,
        CancellationToken cancellationToken = default);

    Task CompleteInstrumentMaintenanceAsync(
        Guid instrumentId,
        Guid maintenanceId,
        CompleteInstrumentMaintenanceViewModel model,
        string completedByUserId,
        CancellationToken cancellationToken = default);

    Task MarkInstrumentOutOfServiceAsync(
        Guid instrumentId,
        MarkInstrumentOutOfServiceViewModel model,
        CancellationToken cancellationToken = default);

    Task RestoreInstrumentServiceAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default);

    Task RetireInstrumentAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default);


    // =========================================================
    // Inventory - Queries
    // =========================================================

    Task<IReadOnlyCollection<InventoryItemViewModel>> GetInventoryByLaboratoryAsync(
        Guid laboratoryId,
        string? status = null,
        string? type = null,
        int pageNumber = 1,
        int pageSize = 50,
        CancellationToken cancellationToken = default);

    Task<InventoryDetailsViewModel?> GetInventoryItemDetailsAsync(
        Guid inventoryItemId,
        CancellationToken cancellationToken = default);

    // =========================================================
    // Inventory - Commands
    // =========================================================

    Task CreateInventoryItemAsync(
        CreateInventoryItemViewModel model,
        CancellationToken cancellationToken = default);

    Task UpdateInventoryItemAsync(
        Guid inventoryItemId,
        UpdateInventoryItemViewModel model,
        CancellationToken cancellationToken = default);

    Task ReceiveInventoryStockAsync(
        Guid inventoryItemId,
        ReceiveInventoryStockViewModel model,
        CancellationToken cancellationToken = default);

    Task ConsumeInventoryStockAsync(
        Guid inventoryItemId,
        ConsumeInventoryStockViewModel model,
        CancellationToken cancellationToken = default);

    Task AdjustInventoryStockAsync(
        Guid inventoryItemId,
        AdjustInventoryStockViewModel model,
        CancellationToken cancellationToken = default);

    Task QuarantineInventoryLotAsync(
        Guid inventoryItemId,
        Guid lotId,
        CancellationToken cancellationToken = default);

    Task ReleaseInventoryLotAsync(
        Guid inventoryItemId,
        Guid lotId,
        CancellationToken cancellationToken = default);

    Task DisposeInventoryLotAsync(
        Guid inventoryItemId,
        DisposeInventoryLotViewModel model,
        CancellationToken cancellationToken = default);

    Task DeactivateInventoryItemAsync(
        Guid inventoryItemId,
        CancellationToken cancellationToken = default);

    Task ReactivateInventoryItemAsync(
        Guid inventoryItemId,
        CancellationToken cancellationToken = default);

    Task DiscontinueInventoryItemAsync(
        Guid inventoryItemId,
        CancellationToken cancellationToken = default);


    // =========================================================
    // Protocols - Queries
    // =========================================================

    Task<IReadOnlyCollection<ProtocolViewModel>> GetProtocolsByLaboratoryAsync(
        Guid laboratoryId,
        CancellationToken cancellationToken = default);

    Task<ProtocolDetailsViewModel?> GetProtocolDetailsAsync(
        Guid protocolId,
        CancellationToken cancellationToken = default);

    // =========================================================
    // Protocols - Commands
    // =========================================================

    Task<Guid> CreateProtocolAsync(
    CreateProtocolViewModel model,
    CancellationToken cancellationToken = default);

    Task UpdateProtocolAsync(
        Guid protocolId,
        UpdateProtocolViewModel model,
        CancellationToken cancellationToken = default);

    Task<Guid> AddProtocolStepAsync(
        Guid protocolId,
        ProtocolStepInputViewModel model,
        CancellationToken cancellationToken = default);

    Task UpdateProtocolStepAsync(
        Guid protocolId,
        Guid stepId,
        ProtocolStepInputViewModel model,
        CancellationToken cancellationToken = default);

    Task RemoveProtocolStepAsync(
        Guid protocolId,
        Guid stepId,
        CancellationToken cancellationToken = default);

    Task ActivateProtocolAsync(
        Guid protocolId,
        CancellationToken cancellationToken = default);

    Task DeprecateProtocolAsync(
        Guid protocolId,
        CancellationToken cancellationToken = default);

    Task ArchiveProtocolAsync(
        Guid protocolId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<LaboratoryListItemViewModel>>
    GetMyLaboratoriesAsync(
        string userId,
        CancellationToken cancellationToken = default);
}
