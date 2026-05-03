namespace ToDoList.Application.Dtos;

public class UserTaskDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string IsCompleted { get; set; }
    public string DueDate { get; set; }
}

public class UserTaskListDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string IsCompleted { get; set; }
    public string DueDate { get; set; }

}
public class CreateUserTaskDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime DueDate { get; set; }
}
