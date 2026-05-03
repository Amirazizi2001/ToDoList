namespace ToDoList.Domain.Entites;

public class UserTask
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime DueDate { get; set; }
    public UserTask()
    {

    }
    public UserTask(string title, string description, bool isCompleted, DateTime dueDate)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        IsCompleted = isCompleted;
        DueDate = dueDate;

    }
}
