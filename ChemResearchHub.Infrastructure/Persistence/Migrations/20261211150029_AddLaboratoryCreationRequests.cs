using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChemResearchHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLaboratoryCreationRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "WorkItemUserAlerts",
                newName: "WorkItemUserAlerts",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "WorkItemTransitions",
                newName: "WorkItemTransitions",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "WorkItems",
                newName: "WorkItems",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "WorkItemBlocks",
                newName: "WorkItemBlocks",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "WorkItemAssignments",
                newName: "WorkItemAssignments",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "Samples",
                newName: "Samples",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "Results",
                newName: "Results",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "Projects",
                newName: "Projects",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "Notifications",
                newName: "Notifications",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "Experiments",
                newName: "Experiments",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "DecisionLogs",
                newName: "DecisionLogs",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "Boards",
                newName: "Boards",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "BoardColumns",
                newName: "BoardColumns",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "Attachments",
                newName: "Attachments",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "AspNetUserTokens",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "AspNetUsers",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "AspNetUserRoles",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "AspNetUserLogins",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "AspNetUserClaims",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "AspNetRoles",
                newSchema: "pubbo");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "AspNetRoleClaims",
                newSchema: "pubbo");

            migrationBuilder.CreateTable(
                name: "LaboratoryCreationRequests",
                schema: "pubbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    InitialManagerUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RequestedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ReviewerUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    LimsLaboratoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SubmittedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LaboratoryCreationRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MeetingSeries",
                schema: "pubbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DefaultDurationMinutes = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingSeries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MeetingTemplates",
                schema: "pubbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    DefaultDurationMinutes = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LaboratoryRequestHistories",
                schema: "pubbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<int>(type: "int", nullable: false),
                    PreviousStatus = table.Column<int>(type: "int", nullable: true),
                    NewStatus = table.Column<int>(type: "int", nullable: false),
                    PerformedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LaboratoryRequestHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LaboratoryRequestHistories_LaboratoryCreationRequests_RequestId",
                        column: x => x.RequestId,
                        principalSchema: "pubbo",
                        principalTable: "LaboratoryCreationRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeetingSessions",
                schema: "pubbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    MeetingSeriesId = table.Column<int>(type: "int", nullable: true),
                    ScheduledStartAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlannedDurationMinutes = table.Column<int>(type: "int", nullable: false),
                    ActualStartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualEndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TimerState = table.Column<int>(type: "int", nullable: false),
                    TimerPausedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AccumulatedPauseSeconds = table.Column<int>(type: "int", nullable: false),
                    CurrentAgendaItemIndex = table.Column<int>(type: "int", nullable: false),
                    FacilitatorUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeetingSessions_MeetingSeries_MeetingSeriesId",
                        column: x => x.MeetingSeriesId,
                        principalSchema: "pubbo",
                        principalTable: "MeetingSeries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "MeetingActionItems",
                schema: "pubbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeetingSessionId = table.Column<int>(type: "int", nullable: false),
                    MeetingDecisionId = table.Column<int>(type: "int", nullable: true),
                    ProjectId = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    AssignedToUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcceptanceCriteria = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    WorkItemId = table.Column<int>(type: "int", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingActionItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeetingActionItems_MeetingSessions_MeetingSessionId",
                        column: x => x.MeetingSessionId,
                        principalSchema: "pubbo",
                        principalTable: "MeetingSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeetingAgendaItems",
                schema: "pubbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeetingSessionId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    PresenterUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ProjectId = table.Column<int>(type: "int", nullable: true),
                    ExpectedOutcome = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ActualStartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualEndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExtendedSeconds = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingAgendaItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeetingAgendaItems_MeetingSessions_MeetingSessionId",
                        column: x => x.MeetingSessionId,
                        principalSchema: "pubbo",
                        principalTable: "MeetingSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeetingDecisions",
                schema: "pubbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeetingSessionId = table.Column<int>(type: "int", nullable: false),
                    AgendaItemId = table.Column<int>(type: "int", nullable: true),
                    ProjectId = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    DecidedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    DecidedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SupersededByDecisionId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingDecisions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeetingDecisions_MeetingSessions_MeetingSessionId",
                        column: x => x.MeetingSessionId,
                        principalSchema: "pubbo",
                        principalTable: "MeetingSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeetingParkingLotItems",
                schema: "pubbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeetingSessionId = table.Column<int>(type: "int", nullable: false),
                    AgendaItemId = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    RaisedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    AssignedToUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ProjectId = table.Column<int>(type: "int", nullable: true),
                    TargetMeetingSessionId = table.Column<int>(type: "int", nullable: true),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingParkingLotItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeetingParkingLotItems_MeetingSessions_MeetingSessionId",
                        column: x => x.MeetingSessionId,
                        principalSchema: "pubbo",
                        principalTable: "MeetingSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeetingParticipants",
                schema: "pubbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeetingSessionId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LeftAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingParticipants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeetingParticipants_MeetingSessions_MeetingSessionId",
                        column: x => x.MeetingSessionId,
                        principalSchema: "pubbo",
                        principalTable: "MeetingSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeetingTimerEvents",
                schema: "pubbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeetingSessionId = table.Column<int>(type: "int", nullable: false),
                    AgendaItemId = table.Column<int>(type: "int", nullable: true),
                    EventType = table.Column<int>(type: "int", nullable: false),
                    PerformedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DurationSeconds = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CorrelationId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingTimerEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeetingTimerEvents_MeetingSessions_MeetingSessionId",
                        column: x => x.MeetingSessionId,
                        principalSchema: "pubbo",
                        principalTable: "MeetingSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryCreationRequests_Code",
                schema: "pubbo",
                table: "LaboratoryCreationRequests",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryCreationRequests_LimsLaboratoryId",
                schema: "pubbo",
                table: "LaboratoryCreationRequests",
                column: "LimsLaboratoryId",
                unique: true,
                filter: "[LimsLaboratoryId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryCreationRequests_RequestedByUserId_Status",
                schema: "pubbo",
                table: "LaboratoryCreationRequests",
                columns: new[] { "RequestedByUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryRequestHistories_RequestId_CreatedAt",
                schema: "pubbo",
                table: "LaboratoryRequestHistories",
                columns: new[] { "RequestId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MeetingActionItems_AssignedToUserId",
                schema: "pubbo",
                table: "MeetingActionItems",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingActionItems_DueDate",
                schema: "pubbo",
                table: "MeetingActionItems",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingActionItems_MeetingSessionId",
                schema: "pubbo",
                table: "MeetingActionItems",
                column: "MeetingSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingActionItems_Status",
                schema: "pubbo",
                table: "MeetingActionItems",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingActionItems_WorkItemId",
                schema: "pubbo",
                table: "MeetingActionItems",
                column: "WorkItemId",
                unique: true,
                filter: "[WorkItemId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingAgendaItems_MeetingSessionId_SortOrder",
                schema: "pubbo",
                table: "MeetingAgendaItems",
                columns: new[] { "MeetingSessionId", "SortOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MeetingAgendaItems_Status",
                schema: "pubbo",
                table: "MeetingAgendaItems",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingDecisions_MeetingSessionId",
                schema: "pubbo",
                table: "MeetingDecisions",
                column: "MeetingSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingDecisions_ProjectId",
                schema: "pubbo",
                table: "MeetingDecisions",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingDecisions_Status",
                schema: "pubbo",
                table: "MeetingDecisions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingParkingLotItems_MeetingSessionId",
                schema: "pubbo",
                table: "MeetingParkingLotItems",
                column: "MeetingSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingParkingLotItems_ProjectId",
                schema: "pubbo",
                table: "MeetingParkingLotItems",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingParkingLotItems_Status",
                schema: "pubbo",
                table: "MeetingParkingLotItems",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingParkingLotItems_TargetMeetingSessionId",
                schema: "pubbo",
                table: "MeetingParkingLotItems",
                column: "TargetMeetingSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingParticipants_MeetingSessionId_UserId",
                schema: "pubbo",
                table: "MeetingParticipants",
                columns: new[] { "MeetingSessionId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MeetingParticipants_UserId",
                schema: "pubbo",
                table: "MeetingParticipants",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingSeries_IsActive",
                schema: "pubbo",
                table: "MeetingSeries",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingSessions_FacilitatorUserId",
                schema: "pubbo",
                table: "MeetingSessions",
                column: "FacilitatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingSessions_MeetingSeriesId",
                schema: "pubbo",
                table: "MeetingSessions",
                column: "MeetingSeriesId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingSessions_ScheduledStartAt",
                schema: "pubbo",
                table: "MeetingSessions",
                column: "ScheduledStartAt");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingSessions_Status",
                schema: "pubbo",
                table: "MeetingSessions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingTemplates_IsActive",
                schema: "pubbo",
                table: "MeetingTemplates",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingTimerEvents_CorrelationId",
                schema: "pubbo",
                table: "MeetingTimerEvents",
                column: "CorrelationId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingTimerEvents_MeetingSessionId_OccurredAt",
                schema: "pubbo",
                table: "MeetingTimerEvents",
                columns: new[] { "MeetingSessionId", "OccurredAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LaboratoryRequestHistories",
                schema: "pubbo");

            migrationBuilder.DropTable(
                name: "MeetingActionItems",
                schema: "pubbo");

            migrationBuilder.DropTable(
                name: "MeetingAgendaItems",
                schema: "pubbo");

            migrationBuilder.DropTable(
                name: "MeetingDecisions",
                schema: "pubbo");

            migrationBuilder.DropTable(
                name: "MeetingParkingLotItems",
                schema: "pubbo");

            migrationBuilder.DropTable(
                name: "MeetingParticipants",
                schema: "pubbo");

            migrationBuilder.DropTable(
                name: "MeetingTemplates",
                schema: "pubbo");

            migrationBuilder.DropTable(
                name: "MeetingTimerEvents",
                schema: "pubbo");

            migrationBuilder.DropTable(
                name: "LaboratoryCreationRequests",
                schema: "pubbo");

            migrationBuilder.DropTable(
                name: "MeetingSessions",
                schema: "pubbo");

            migrationBuilder.DropTable(
                name: "MeetingSeries",
                schema: "pubbo");

            migrationBuilder.RenameTable(
                name: "WorkItemUserAlerts",
                schema: "pubbo",
                newName: "WorkItemUserAlerts");

            migrationBuilder.RenameTable(
                name: "WorkItemTransitions",
                schema: "pubbo",
                newName: "WorkItemTransitions");

            migrationBuilder.RenameTable(
                name: "WorkItems",
                schema: "pubbo",
                newName: "WorkItems");

            migrationBuilder.RenameTable(
                name: "WorkItemBlocks",
                schema: "pubbo",
                newName: "WorkItemBlocks");

            migrationBuilder.RenameTable(
                name: "WorkItemAssignments",
                schema: "pubbo",
                newName: "WorkItemAssignments");

            migrationBuilder.RenameTable(
                name: "Samples",
                schema: "pubbo",
                newName: "Samples");

            migrationBuilder.RenameTable(
                name: "Results",
                schema: "pubbo",
                newName: "Results");

            migrationBuilder.RenameTable(
                name: "Projects",
                schema: "pubbo",
                newName: "Projects");

            migrationBuilder.RenameTable(
                name: "Notifications",
                schema: "pubbo",
                newName: "Notifications");

            migrationBuilder.RenameTable(
                name: "Experiments",
                schema: "pubbo",
                newName: "Experiments");

            migrationBuilder.RenameTable(
                name: "DecisionLogs",
                schema: "pubbo",
                newName: "DecisionLogs");

            migrationBuilder.RenameTable(
                name: "Boards",
                schema: "pubbo",
                newName: "Boards");

            migrationBuilder.RenameTable(
                name: "BoardColumns",
                schema: "pubbo",
                newName: "BoardColumns");

            migrationBuilder.RenameTable(
                name: "Attachments",
                schema: "pubbo",
                newName: "Attachments");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                schema: "pubbo",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                schema: "pubbo",
                newName: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                schema: "pubbo",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                schema: "pubbo",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                schema: "pubbo",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                schema: "pubbo",
                newName: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                schema: "pubbo",
                newName: "AspNetRoleClaims");
        }
    }
}
