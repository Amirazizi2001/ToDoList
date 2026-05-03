using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using OnlineLawyer.Application.Common.Filters;
using OnlineLawyer.Application.Common.Models;
using ToDoList.Application.Common.Interfaces;
using ToDoList.Application.Dtos;
using ToDoList.Domain.Entites;

namespace ToDoList.Infrastructure.Services;

public class TaskService : ITaskService
{
    private readonly ToDoListDb _context;
    private readonly IMapper _mapper;
    public TaskService(ToDoListDb context,IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<OperationResult> AddTask(CreateUserTaskDto dto)
    {
        var task=_mapper.Map<UserTask>(dto);
        try
        {
            _context.UserTasks.Add(task);
            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = "با موفقیت انجام شد" };
        }
        catch (Exception ex)
        {
            return new OperationResult { Success=false,Message= ex.Message };
        }
    }

    public async Task<OperationResult> ChangeTaskStatus(Guid id, bool isCompleted)
    {
        var task=await _context.UserTasks.FirstOrDefaultAsync(t=>t.Id==id);
        if (task == null)
            return new OperationResult { Success = false, Message = "تسک مورد نظر یافت نشد" };
        
        try
        {
           
            task.IsCompleted = isCompleted;
            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = "با موفقیت انجام شد" };
        }
        catch (Exception ex)
        {
            return new OperationResult { Success = false, Message = ex.Message };
        }

    }

    public async Task<OperationResult> DeleteTask(Guid id)
    {
        var task = await _context.UserTasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task == null)
            return new OperationResult { Success = false, Message = "تسک مورد نظر یافت نشد" };
        try
        {
            _context.UserTasks.Remove(task);
            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = "با موفقیت انجام شد" };
        }
        catch (Exception ex)
        {
            return new OperationResult { Success = false, Message = ex.Message };
        }
    }

    public async Task<PagedResult<UserTaskListDto>> GetAllTasks(Filter filter)
    {
        var query = _context.UserTasks.AsNoTracking().AsQueryable();
        if(!string.IsNullOrWhiteSpace(filter.Search))
            query=query.Where(t=>t.Title.Contains(filter.Search));
        var count=await query.CountAsync();
        var items= await query.ProjectTo<UserTaskListDto>(_mapper.ConfigurationProvider)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize).ToListAsync();

        return new PagedResult<UserTaskListDto>
        {
            Items = items,
            Count = count,
            Page=filter.Page,
            PageSize=filter.PageSize

        };
    }

    public async Task<UserTaskDto?> GetTaskById(Guid id)=>
        await _context.UserTasks.AsNoTracking().ProjectTo<UserTaskDto>(_mapper.ConfigurationProvider)
        .FirstOrDefaultAsync(t=>t.Id == id);
    

    public async Task<OperationResult> UpdateTask(Guid id, CreateUserTaskDto dto)
    {
        var task = await _context.UserTasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task == null)
            return new OperationResult { Success = false, Message = "تسک مورد نظر یافت نشد" };
        try
        {
            _mapper.Map(dto, task);
            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = "با موفقیت انجام شد" };
        }
        catch (Exception ex)
        {
            return new OperationResult { Success = false, Message = ex.Message };
        }
    }
}
