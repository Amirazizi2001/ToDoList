using AutoMapper;
using OnlineLawyer.Application.Common.Tool;
using ToDoList.Application.Dtos;

using ToDoList.Domain.Entites;
namespace ToDoList.Application.Mapping;

public class UserTaskProfile:Profile
{
    public UserTaskProfile()
    {
        CreateMap<CreateUserTaskDto,UserTask>()
            .ConstructUsing(u=>new UserTask(u.Title,u.Description,u.IsCompleted,u.DueDate));

        CreateMap<UserTask,UserTaskDto>()
            .ForMember(dest=>dest.DueDate,opt=>opt.MapFrom(src=>src.DueDate.PersianCalender()))
            .ForMember(dest=>dest.IsCompleted,opt=>opt.MapFrom(src=>src.IsCompleted.BoolToString()));

        CreateMap<UserTask, UserTaskListDto>()
            .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDate.PersianCalender()))
            .ForMember(dest => dest.IsCompleted, opt => opt.MapFrom(src => src.IsCompleted.BoolToString()));
            


    }
}
