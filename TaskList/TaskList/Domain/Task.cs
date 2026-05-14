using TaskList.ValueObjects;

namespace TaskList.Domain;

public class Task
{
    public string Id { get; private set; }
    
    public string Title { get; private set; }
    
    public int ProjectId { get; private set; }
    
    public DateTime CreatedAt { get; private set; }
    
    public Deadline? Deadline { get; private set; }

    public void Create(string taskId, string taskTitle, int projectId, Deadline? deadLine)
    {
        this.Id = taskId;
        this.Title = taskTitle;
        this.ProjectId = projectId;
        this.CreatedAt = DateTime.Now;
        this.Deadline = deadLine;
    }
}