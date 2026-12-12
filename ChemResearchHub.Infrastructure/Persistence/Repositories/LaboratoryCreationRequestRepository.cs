
using ChemResearchHub.Application.LaboratoryCreationRequests.Dtos;
using ChemResearchHub.Application.LaboratoryCreationRequests.Repositories;
using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;
using Microsoft.EntityFrameworkCore;

namespace ChemResearchHub.Infrastructure.Persistence.Repositories;

public sealed class LaboratoryCreationRequestRepository
    : ILaboratoryCreationRequestRepository
{
    private readonly ApplicationDbContext _context;

    public LaboratoryCreationRequestRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LaboratoryCreationRequestDto>> GetAllAsync(
        LaboratoryCreationRequestStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = BuildRequestQuery();

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LaboratoryCreationRequestDto>> GetByRequesterAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Array.Empty<LaboratoryCreationRequestDto>();

        return await BuildRequestQuery()
            .Where(x => x.RequestedByUserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<LaboratoryCreationRequestDetailsDto?> GetDetailsAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var request = await BuildRequestQuery()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (request is null)
            return null;

        var history = await (
            from item in _context.LaboratoryRequestHistories.AsNoTracking()
            join user in _context.Users.AsNoTracking()
                on item.PerformedByUserId equals user.Id
            where item.RequestId == id
            orderby item.CreatedAt, item.Id
            select new LaboratoryRequestHistoryDto
            {
                Id = item.Id,
                RequestId = item.RequestId,
                PreviousStatus = item.PreviousStatus,
                NewStatus = item.NewStatus,
                PerformedByUserId = item.PerformedByUserId,
                PerformedByUserName = user.FullName,
                Comment = item.Comment,
                CreatedAt = item.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new LaboratoryCreationRequestDetailsDto
        {
            Request = request,
            History = history
        };
    }

    public Task<LaboratoryCreationRequest?> GetEntityByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return _context.LaboratoryCreationRequests
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<bool> IsActiveUserAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Task.FromResult(false);

        return _context.Users.AnyAsync(
            x => x.Id == userId && x.IsActive,
            cancellationToken);
    }

    public Task<bool> CodeExistsAsync(
        string code,
        int? excludedRequestId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.LaboratoryCreationRequests
            .Where(x =>
                x.Code == code &&
                x.Status != LaboratoryCreationRequestStatus.Rejected &&
                x.Status != LaboratoryCreationRequestStatus.Cancelled);

        if (excludedRequestId.HasValue)
        {
            query = query.Where(x => x.Id != excludedRequestId.Value);
        }

        return query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(
        LaboratoryCreationRequest request,
        LaboratoryRequestHistory initialHistory,
        CancellationToken cancellationToken = default)
    {
        await _context.LaboratoryCreationRequests.AddAsync(
            request,
            cancellationToken);

        await _context.LaboratoryRequestHistories.AddAsync(
            initialHistory,
            cancellationToken);
    }

    public async Task AddHistoryAsync(
        LaboratoryRequestHistory history,
        CancellationToken cancellationToken = default)
    {
        await _context.LaboratoryRequestHistories.AddAsync(
            history,
            cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<LaboratoryCreationRequestDto> BuildRequestQuery()
    {
        return
            from request in _context.LaboratoryCreationRequests.AsNoTracking()

            join manager in _context.Users.AsNoTracking()
                on request.InitialManagerUserId equals manager.Id

            join requester in _context.Users.AsNoTracking()
                on request.RequestedByUserId equals requester.Id

            join reviewerUser in _context.Users.AsNoTracking()
                on request.ReviewerUserId equals reviewerUser.Id
                into reviewerGroup

            from reviewer in reviewerGroup.DefaultIfEmpty()

            select new LaboratoryCreationRequestDto
            {
                Id = request.Id,
                Name = request.Name,
                Code = request.Code,
                Description = request.Description,

                InitialManagerUserId = request.InitialManagerUserId,
                InitialManagerName = manager.FullName,

                RequestedByUserId = request.RequestedByUserId,
                RequestedByUserName = requester.FullName,

                ReviewerUserId = request.ReviewerUserId,
                ReviewerUserName = reviewer == null
                    ? null
                    : reviewer.FullName,

                Status = request.Status,
                LimsLaboratoryId = request.LimsLaboratoryId,

                CreatedAt = request.CreatedAt,
                SubmittedAtUtc = request.SubmittedAtUtc,
                ReviewedAtUtc = request.ReviewedAtUtc
            };
    }
}
