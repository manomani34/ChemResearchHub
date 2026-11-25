
namespace ChemResearchHub.Web.Authorization.Permissions;

public static class PermissionCatalog
{
    public static IReadOnlyList<PermissionDefinition> All { get; } =
    [
        // =========================================================
        // Users
        // =========================================================

        new("Users.View", "View users", "Users", "View user accounts."),
        new("Users.Create", "Create users", "Users", "Create user accounts."),
        new("Users.Edit", "Edit users", "Users", "Edit user information."),
        new("Users.Delete", "Delete users", "Users", "Delete user accounts."),

        // =========================================================
        // Roles
        // =========================================================

        new("Roles.View", "View roles", "Roles", "View application roles."),
        new("Roles.Create", "Create roles", "Roles", "Create application roles."),
        new("Roles.Edit", "Edit roles", "Roles", "Edit application roles."),
        new("Roles.Delete", "Delete roles", "Roles", "Delete application roles."),
        new("Roles.ManagePermissions", "Manage role permissions", "Roles",
            "Assign or remove permissions from roles."),

        // =========================================================
        // Projects
        // =========================================================

        new("Projects.View", "View projects", "Projects", "View research projects."),
        new("Projects.Create", "Create projects", "Projects", "Create research projects."),
        new("Projects.Edit", "Edit projects", "Projects", "Edit research projects."),
        new("Projects.Delete", "Delete projects", "Projects", "Delete research projects."),

        // =========================================================
        // Experiments
        // =========================================================

        new("Experiments.View", "View experiments", "Experiments", "View experiments."),
        new("Experiments.Create", "Create experiments", "Experiments", "Create experiments."),
        new("Experiments.Edit", "Edit experiments", "Experiments", "Edit experiments."),
        new("Experiments.Delete", "Delete experiments", "Experiments", "Delete experiments."),

        // =========================================================
        // Samples
        // =========================================================

        new("Samples.View", "View samples", "Samples", "View research samples."),
        new("Samples.Create", "Create samples", "Samples", "Register research samples."),
        new("Samples.Edit", "Edit samples", "Samples", "Edit research samples."),
        new("Samples.Delete", "Delete samples", "Samples", "Delete research samples."),

        // =========================================================
        // Results
        // =========================================================

        new("Results.View", "View results", "Results", "View research results."),
        new("Results.Create", "Create results", "Results", "Register research results."),
        new("Results.Edit", "Edit results", "Results", "Edit research results."),
        new("Results.Delete", "Delete results", "Results", "Delete research results."),

        // =========================================================
        // Research Reviews
        // =========================================================

        new("ResearchReviews.View", "View reviews", "Research Reviews", "View research reviews."),
        new("ResearchReviews.Submit", "Submit for review", "Research Reviews", "Submit work for review."),
        new("ResearchReviews.Review", "Review submissions", "Research Reviews", "Review submitted work."),
        new("ResearchReviews.Approve", "Approve submissions", "Research Reviews", "Approve submitted work."),

        // =========================================================
        // Decision Logs
        // =========================================================

        new("DecisionLogs.View", "View decision logs", "Decision Logs", "View research decision logs."),
        new("DecisionLogs.Create", "Create decision logs", "Decision Logs", "Record research decisions."),
        new("DecisionLogs.Edit", "Edit decision logs", "Decision Logs", "Edit research decisions."),
        new("DecisionLogs.Delete", "Delete decision logs", "Decision Logs", "Delete research decisions."),

        // =========================================================
        // Work Items
        // =========================================================

        new("WorkItems.View", "View work items", "Work Items", "View research work items."),
        new("WorkItems.Create", "Create work items", "Work Items", "Create research work items."),
        new("WorkItems.Edit", "Edit work items", "Work Items", "Edit research work items."),
        new("WorkItems.Delete", "Delete work items", "Work Items", "Delete research work items."),
        new("WorkItems.Move", "Move work items", "Work Items", "Move work items between board columns."),
        new("WorkItems.ManageStatus", "Manage work item status", "Work Items", "Complete and reopen work items."),
        new("WorkItems.ManageBlock", "Manage work item blocks", "Work Items", "Block and unblock work items."),

        // =========================================================
        // Laboratory - Laboratories
        // =========================================================

        new("Laboratory.Laboratories.View", "View laboratories", "Laboratories",
            "View laboratory information."),
        new("Laboratory.Laboratories.Create", "Create laboratories", "Laboratories",
            "Register new laboratories."),
        new("Laboratory.Laboratories.Edit", "Edit laboratories", "Laboratories",
            "Edit laboratory information."),
        new("Laboratory.Laboratories.ManageMembers", "Manage laboratory members", "Laboratories",
            "Add, update or remove laboratory members."),
        new("Laboratory.Laboratories.ChangeStatus", "Change laboratory status", "Laboratories",
            "Change laboratory status."),
        new("Laboratory.Laboratories.ViewAll", "View all laboratories", "Laboratories",
            "View laboratories belonging to all users."),

        // =========================================================
        // Laboratory - Samples
        // =========================================================

        new("Laboratory.Samples.View", "View laboratory samples", "Laboratory Samples",
            "View laboratory samples."),
        new("Laboratory.Samples.Create", "Register laboratory samples", "Laboratory Samples",
            "Register new laboratory samples."),
        new("Laboratory.Samples.Edit", "Edit laboratory samples", "Laboratory Samples",
            "Edit laboratory sample information."),
        new("Laboratory.Samples.Manage", "Manage laboratory samples", "Laboratory Samples",
            "Receive, prepare, assign and manage sample analysis lifecycle."),
        new("Laboratory.Samples.Archive", "Archive laboratory samples", "Laboratory Samples",
            "Archive laboratory samples."),
        new("Laboratory.Samples.ViewAll", "View all laboratory samples", "Laboratory Samples",
            "View samples belonging to all users."),

        // =========================================================
        // Laboratory - Experiments
        // =========================================================

        new("Laboratory.Experiments.View", "View laboratory experiments", "Laboratory Experiments",
            "View laboratory experiments."),
        new("Laboratory.Experiments.Create", "Create laboratory experiments", "Laboratory Experiments",
            "Create laboratory experiments."),
        new("Laboratory.Experiments.Edit", "Edit laboratory experiments", "Laboratory Experiments",
            "Edit laboratory experiment information."),
        new("Laboratory.Experiments.Assign", "Assign laboratory experiments", "Laboratory Experiments",
            "Assign experiments to users."),
        new("Laboratory.Experiments.ManageStatus", "Manage experiment status", "Laboratory Experiments",
            "Start, complete or cancel experiments."),
        new("Laboratory.Experiments.Archive", "Archive laboratory experiments", "Laboratory Experiments",
            "Archive laboratory experiments."),
        new("Laboratory.Experiments.ViewAll", "View all laboratory experiments", "Laboratory Experiments",
            "View experiments belonging to all laboratories."),

        // =========================================================
        // Laboratory - Results
        // =========================================================

        new("Laboratory.Results.View", "View laboratory results", "Laboratory Results",
            "View laboratory results."),
        new("Laboratory.Results.Create", "Create laboratory results", "Laboratory Results",
            "Create laboratory results."),
        new("Laboratory.Results.Edit", "Edit laboratory results", "Laboratory Results",
            "Edit laboratory results."),
        new("Laboratory.Results.ManageEntries", "Manage result entries", "Laboratory Results",
            "Add, edit or remove result entries."),
        new("Laboratory.Results.Submit", "Submit laboratory results", "Laboratory Results",
            "Submit results for review."),
        new("Laboratory.Results.Review", "Review laboratory results", "Laboratory Results",
            "Start reviewing submitted results."),
        new("Laboratory.Results.Approve", "Approve laboratory results", "Laboratory Results",
            "Approve laboratory results."),
        new("Laboratory.Results.Reject", "Reject laboratory results", "Laboratory Results",
            "Reject laboratory results."),
        new("Laboratory.Results.Archive", "Archive laboratory results", "Laboratory Results",
            "Archive laboratory results."),
        new("Laboratory.Results.ViewAll", "View all laboratory results", "Laboratory Results",
            "View results belonging to all laboratories."),

        // =========================================================
        // Laboratory - Instruments
        // =========================================================

        new("Laboratory.Instruments.View", "View instruments", "Laboratory Instruments",
            "View laboratory instruments."),
        new("Laboratory.Instruments.Create", "Register instruments", "Laboratory Instruments",
            "Register laboratory instruments."),
        new("Laboratory.Instruments.Edit", "Edit instruments", "Laboratory Instruments",
            "Edit instrument information."),
        new("Laboratory.Instruments.ManageStatus", "Manage instrument status", "Laboratory Instruments",
            "Change instrument availability and operational status."),
        new("Laboratory.Instruments.ManageMaintenance", "Manage instrument maintenance", "Laboratory Instruments",
            "Register and complete instrument maintenance."),

        // =========================================================
        // Laboratory - Inventory
        // =========================================================

        new("Laboratory.Inventory.View", "View inventory", "Laboratory Inventory",
            "View laboratory inventory."),
        new("Laboratory.Inventory.Create", "Create inventory items", "Laboratory Inventory",
            "Register inventory items."),
        new("Laboratory.Inventory.Edit", "Edit inventory items", "Laboratory Inventory",
            "Edit inventory item information."),
        new("Laboratory.Inventory.ManageLots", "Manage inventory lots", "Laboratory Inventory",
            "Receive, consume, adjust, quarantine, release or dispose inventory lots."),

        // =========================================================
        // Laboratory - Protocols
        // =========================================================

        new("Laboratory.Protocols.View", "View protocols", "Laboratory Protocols",
            "View laboratory protocols."),
        new("Laboratory.Protocols.Create", "Create protocols", "Laboratory Protocols",
            "Create laboratory protocols."),
        new("Laboratory.Protocols.Edit", "Edit protocols", "Laboratory Protocols",
            "Edit protocol information."),
        new("Laboratory.Protocols.ManageSteps", "Manage protocol steps", "Laboratory Protocols",
            "Add, edit or remove protocol steps."),
        new("Laboratory.Protocols.Activate", "Activate protocols", "Laboratory Protocols",
            "Activate laboratory protocols."),
        new("Laboratory.Protocols.Deprecate", "Deprecate protocols", "Laboratory Protocols",
            "Deprecate laboratory protocols."),
        new("Laboratory.Protocols.Archive", "Archive protocols", "Laboratory Protocols",
            "Archive laboratory protocols."),
        new("Laboratory.Protocols.ViewAll", "View all protocols", "Laboratory Protocols",
            "View protocols belonging to all laboratories."),

        // =========================================================
        // Laboratory - Sample Requests
        // =========================================================

        new("Laboratory.SampleRequests.View", "View sample requests", "Laboratory Sample Requests",
            "View laboratory sample requests."),
        new("Laboratory.SampleRequests.Create", "Create sample requests", "Laboratory Sample Requests",
            "Create laboratory sample requests."),
        new("Laboratory.SampleRequests.Edit", "Edit sample requests", "Laboratory Sample Requests",
            "Edit laboratory sample requests."),
        new("Laboratory.SampleRequests.Submit", "Submit sample requests", "Laboratory Sample Requests",
            "Submit sample requests for review."),
        new("Laboratory.SampleRequests.Review", "Review sample requests", "Laboratory Sample Requests",
            "Start reviewing sample requests."),
        new("Laboratory.SampleRequests.Approve", "Approve sample requests", "Laboratory Sample Requests",
            "Approve sample requests."),
        new("Laboratory.SampleRequests.Reject", "Reject sample requests", "Laboratory Sample Requests",
            "Reject sample requests."),
        new("Laboratory.SampleRequests.Cancel", "Cancel sample requests", "Laboratory Sample Requests",
            "Cancel sample requests."),
        new("Laboratory.SampleRequests.Fulfill", "Fulfill sample requests", "Laboratory Sample Requests",
            "Fulfill approved sample requests."),

        // =========================================================
        // Laboratory - Files
        // =========================================================

        new("Laboratory.Files.View", "View laboratory files", "Laboratory Files",
            "View laboratory files and download file content."),
        new("Laboratory.Files.Upload", "Upload laboratory files", "Laboratory Files",
            "Upload files to the laboratory service."),
        new("Laboratory.Files.Link", "Link laboratory files", "Laboratory Files",
            "Link files to laboratory entities."),
        new("Laboratory.Files.Unlink", "Unlink laboratory files", "Laboratory Files",
            "Remove file references from laboratory entities."),
        new("Laboratory.Files.EditDescription", "Edit file descriptions", "Laboratory Files",
            "Edit laboratory file descriptions."),
        new("Laboratory.Files.ManageStatus", "Manage laboratory file status", "Laboratory Files",
            "Quarantine, release or reject laboratory files."),
       new("Laboratory.Files.Delete", "Delete laboratory files", "Laboratory Files",
            "Delete laboratory files."),
       new("Laboratory.Files.ViewAll", "View all laboratory files", "Laboratory Files",
            "Allow administrators to view and download files across all laboratories.")
    ];

    public static bool Exists(string permission) =>
        All.Any(x => string.Equals(
            x.Name,
            permission,
            StringComparison.OrdinalIgnoreCase));

    public static PermissionDefinition? Find(string permission) =>
        All.FirstOrDefault(x => string.Equals(
            x.Name,
            permission,
            StringComparison.OrdinalIgnoreCase));
}
