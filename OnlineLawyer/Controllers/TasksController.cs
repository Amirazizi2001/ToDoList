using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineLawyer.Application.Common.Filters;
using ToDoList.Application.Common.Interfaces;
using ToDoList.Application.Dtos;

namespace ToDoList.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery]Filter filter)
    {
        var tasks=await _taskService.GetAllTasks(filter);
        return Ok(tasks);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTaskById(Guid id)
    {
        var task=await _taskService.GetTaskById(id);
        if (task == null)
            return NotFound("تسک مورد نظر یافت نشد");
        return Ok(task);
 
    }
    [HttpPost]
    public async Task<IActionResult> CreateTask(CreateUserTaskDto dto)
    {
        var result = await _taskService.AddTask(dto);
        if(!result.Success)
            return BadRequest(result.Message);
        return Ok(result.Message);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        var result=await _taskService.DeleteTask(id);
        if (!result.Success)
            return BadRequest(result.Message);
        return Ok(result.Message);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(Guid id,CreateUserTaskDto dto)
    {
        var result= await _taskService.UpdateTask(id,dto);
        if (!result.Success)
            return BadRequest(result.Message);
        return Ok(result.Message);

    }
    [HttpPut("ChangeTaskStatus/{id}")]
    public async Task<IActionResult> ChangeTaskStatus(Guid id,bool isCompleted)
    {
        var result=await _taskService.ChangeTaskStatus(id,isCompleted);
        if (!result.Success)
            return BadRequest(result.Message);
        return Ok(result.Message);
    }
}
