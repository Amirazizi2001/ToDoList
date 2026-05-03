using OnlineLawyer.Application.Common.Filters;
using OnlineLawyer.Application.Common.Models;
using ToDoList.Application.Dtos;

namespace ToDoList.Application.Common.Interfaces;

public interface ITaskService
{
    Task<PagedResult<UserTaskListDto>> GetAllTasks(Filter filter);
    Task<UserTaskDto?> GetTaskById(Guid id);
    Task<OperationResult> AddTask(CreateUserTaskDto dto);
    Task<OperationResult> UpdateTask(Guid id,CreateUserTaskDto dto);
    Task<OperationResult> DeleteTask(Guid id);
    Task<OperationResult> ChangeTaskStatus(Guid id, bool isCompleted);
}
