using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;
using ChemResearchHub.Domain.Entities.Attachment;
using ChemResearchHub.Domain.Entities.Board;
using ChemResearchHub.Domain.Entities.DecisionLog;
using ChemResearchHub.Domain.Entities.Experiment;
using ChemResearchHub.Domain.Entities.Meetings;
using ChemResearchHub.Domain.Entities.Notification;
using ChemResearchHub.Domain.Entities.Project;
using ChemResearchHub.Domain.Entities.Result;
using ChemResearchHub.Domain.Entities.Sample;
using ChemResearchHub.Domain.Entities.Tag;
using ChemResearchHub.Domain.Entities.WorkItem;
using ChemResearchHub.Domain.Entities.WorkItemAssignment;
using ChemResearchHub.Domain.Entities.WorkItemBlock;
using ChemResearchHub.Domain.Entities.WorkItemTag;
using ChemResearchHub.Domain.Entities.WorkItemTransition;
using ChemResearchHub.Domain.Entities.WorkItemUserAlert;
using ChemResearchHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ChemResearchHub.Infrastructure.Persistence;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<WorkItemAssignment> WorkItemAssignments => Set<WorkItemAssignment>();

    public DbSet<DecisionLog> DecisionLogs => Set<DecisionLog>();

    public DbSet<Attachment> Attachments => Set<Attachment>();

    public DbSet<Result> Results => Set<Result>();

    public DbSet<Sample> Samples => Set<Sample>();

    public DbSet<Experiment> Experiments => Set<Experiment>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<WorkItemTag> WorkItemTags => Set<WorkItemTag>();

    public DbSet<WorkItem> WorkItems => Set<WorkItem>();

    public DbSet<WorkItemTransition> WorkItemTransitions => Set<WorkItemTransition>();

    public DbSet<WorkItemBlock> WorkItemBlocks => Set<WorkItemBlock>();

    public DbSet<Board> Boards => Set<Board>();

    public DbSet<BoardColumn> BoardColumns => Set<BoardColumn>();

    public DbSet<WorkItemUserAlert> WorkItemUserAlerts=> Set<WorkItemUserAlert>();

    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<MeetingSeries> MeetingSeries => Set<MeetingSeries>();

    public DbSet<MeetingSession> MeetingSessions => Set<MeetingSession>();

    public DbSet<AgendaItem> MeetingAgendaItems => Set<AgendaItem>();

    public DbSet<MeetingParticipant> MeetingParticipants => Set<MeetingParticipant>();

    public DbSet<ParkingLotItem> MeetingParkingLotItems => Set<ParkingLotItem>();

    public DbSet<MeetingDecision> MeetingDecisions => Set<MeetingDecision>();

    public DbSet<MeetingActionItem> MeetingActionItems => Set<MeetingActionItem>();

    public DbSet<MeetingTimerEvent> MeetingTimerEvents => Set<MeetingTimerEvent>();

    public DbSet<MeetingTemplate> MeetingTemplates => Set<MeetingTemplate>();

    public DbSet<LaboratoryCreationRequest> LaboratoryCreationRequests
    => Set<LaboratoryCreationRequest>();

    public DbSet<LaboratoryRequestHistory> LaboratoryRequestHistories
        => Set<LaboratoryRequestHistory>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("pubbo");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}

