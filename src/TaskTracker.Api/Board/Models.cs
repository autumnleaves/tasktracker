namespace TaskTracker.Api.Board;

// In JSON (and in the database) these are snake_case: "backlog", "todo", "in_progress", "in_review",
// "done", "archived". In board order: cards sort by this. Archived holds finished cards put out of
// the way: the web app hides its column unless asked, and GET /api/cards leaves it out.
public enum CardStatus { Backlog, Todo, InProgress, InReview, Done, Archived }

public enum Priority { Low, Medium, High, Urgent }

public sealed record Column(CardStatus Id, string Name);

public sealed record Label(long Id, string Name, string Color);

/// <summary>An overarching piece of work that cards belong to (each card to at most one).</summary>
public sealed record Project(long Id, string Name, string Color);

public sealed record Card(
    long Id,
    string Title,
    string Description,
    CardStatus Status,
    Priority Priority,
    string? DueDate,
    long Position,
    IReadOnlyList<long> LabelIds,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? CompletedAt,
    // The labels' names, in the same order as LabelIds.
    IReadOnlyList<string> Labels,
    int CommentCount,
    // The card's project, or null for none, and its name.
    long? ProjectId,
    string? Project);

public sealed record Comment(long Id, long CardId, string Author, string Body, DateTimeOffset CreatedAt);

/// <summary>Everything the board page shows, in one response.</summary>
public sealed record BoardView(
    IReadOnlyList<Column> Columns, IReadOnlyList<Card> Cards, IReadOnlyList<Label> Labels, IReadOnlyList<Project> Projects);

/// <summary>
/// A new card. Labels can be given by id (<see cref="LabelIds"/>) or by name (<see cref="Labels"/>,
/// made if they don't exist yet), or both. The project likewise, by <see cref="ProjectId"/> or by
/// name (<see cref="Project"/>), but not both.
/// </summary>
public sealed record CreateCardRequest(
    string? Title,
    string? Description = null,
    CardStatus? Status = null,
    Priority? Priority = null,
    string? DueDate = null,
    long[]? LabelIds = null,
    string[]? Labels = null,
    long? ProjectId = null,
    string? Project = null);

/// <summary>
/// Replaces a card's editable fields (leaving out <see cref="ProjectId"/> takes it out of its
/// project). Its column and order change through a move.
/// </summary>
public sealed record UpdateCardRequest(
    string? Title,
    string? Description = null,
    Priority? Priority = null,
    string? DueDate = null,
    long[]? LabelIds = null,
    long? ProjectId = null);

/// <summary>Moves a card to <see cref="Index"/> in a column (0 is the top; past the end means the bottom).</summary>
public sealed record MoveCardRequest(CardStatus? Status, int? Index = null);

public sealed record LabelRequest(string? Name, string? Color);

public sealed record ProjectRequest(string? Name, string? Color);

public sealed record CommentRequest(string? Body, string? Author = null);

public static class BoardColumns
{
    public static readonly IReadOnlyList<Column> All =
    [
        new(CardStatus.Backlog, "Backlog"),
        new(CardStatus.Todo, "To do"),
        new(CardStatus.InProgress, "In progress"),
        new(CardStatus.InReview, "In review"),
        new(CardStatus.Done, "Done"),
        new(CardStatus.Archived, "Archived"),
    ];
}

/// <summary>The text stored in the database for each enum value: the same as in JSON.</summary>
internal static class Codes
{
    private static readonly Dictionary<CardStatus, string> StatusCodes = new()
    {
        [CardStatus.Backlog] = "backlog",
        [CardStatus.Todo] = "todo",
        [CardStatus.InProgress] = "in_progress",
        [CardStatus.InReview] = "in_review",
        [CardStatus.Done] = "done",
        [CardStatus.Archived] = "archived",
    };

    private static readonly Dictionary<Priority, string> PriorityCodes = new()
    {
        [Priority.Low] = "low",
        [Priority.Medium] = "medium",
        [Priority.High] = "high",
        [Priority.Urgent] = "urgent",
    };

    private static readonly Dictionary<string, CardStatus> Statuses =
        StatusCodes.ToDictionary(kv => kv.Value, kv => kv.Key);

    private static readonly Dictionary<string, Priority> Priorities =
        PriorityCodes.ToDictionary(kv => kv.Value, kv => kv.Key);

    public static string Code(this CardStatus status) => StatusCodes[status];
    public static string Code(this Priority priority) => PriorityCodes[priority];
    public static CardStatus ParseStatus(string code) => Statuses[code];
    public static bool TryParseStatus(string code, out CardStatus status) => Statuses.TryGetValue(code, out status);
    public static bool TryParsePriority(string code, out Priority priority) => Priorities.TryGetValue(code, out priority);
    public static Priority ParsePriority(string code) => Priorities[code];
}
