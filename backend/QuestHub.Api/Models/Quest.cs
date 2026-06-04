namespace QuestHub.Api.Models;

public class Quest {
    public int Id { get; set; }
    public string Title { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public bool IsDone { get; set; }
    public DateTime CreatedAt { get; set; }
}