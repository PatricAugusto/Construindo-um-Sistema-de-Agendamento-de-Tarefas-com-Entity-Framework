public class Task
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public DateTime DueDate { get; set; }
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
}

public enum TaskStatus
{
    Pending,
    InProgress,
    Completed,
    Canceled
}

public enum TaskPriority
{
    Low,
    Medium,
    High
}