
using ChemResearchHub.Application.WorkItems.Dtos;
using ChemResearchHub.Domain.Enums;

namespace ChemResearchHub.Application.WorkItems.Interfaces;

public interface IWorkItemService
{
    Task<IReadOnlyList<WorkItemDto>> GetByBoardColumnIdAsync(
        int boardColumnId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WorkItemDto>> GetAllAsync(
        string? search = null,
        bool? isCompleted = null,
        string? assignedToUserId = null,
        CancellationToken cancellationToken = default,
        IReadOnlyCollection<int>? tagIds = null);

    Task<WorkItemDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<WorkItemDto?> UpdateAsync(
        int id,
        string title,
        string? description,
        WorkItemType type,
        int priority,
        DateTime? dueDate,
        string? assignedToUserId,
        string? changedByUserId,
        CancellationToken cancellationToken = default,
        IReadOnlyCollection<string>? assignedUserIds = null,
        IReadOnlyCollection<int>? tagIds = null,
        bool suppressBaleEditNotification = false);

    Task<WorkItemDto> CreateAsync(
        int projectId,
        int boardColumnId,
        string title,
        string? description,
        WorkItemType type,
        int priority,
        DateTime? dueDate,
        string? assignedToUserId,
        string? changedByUserId,
        CancellationToken cancellationToken = default,
        IReadOnlyCollection<string>? assignedUserIds = null,
        IReadOnlyCollection<int>? tagIds = null);

    Task<bool> MoveAsync(
        int id,
        int boardColumnId,
        int sortOrder,
        string? changedByUserId,
        CancellationToken cancellationToken = default);

    Task<bool> CompleteAsync(
        int id,
        string? changedByUserId,
        CancellationToken cancellationToken = default);

    Task<bool> ReopenAsync(
        int id,
        string? changedByUserId,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        int id,
        string? changedByUserId,
        CancellationToken cancellationToken = default);

    Task<WorkItemDto?> ChangeAssigneeAsync(
    int id,
    string? assignedToUserId,
    string? changedByUserId,
    CancellationToken cancellationToken = default);
}

