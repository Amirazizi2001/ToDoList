using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

using Microsoft.IdentityModel.Tokens;

using OnlineLawyer.Common.Behaviour;

using System.Text;
using ToDoList.Application.Common.Interfaces;
using ToDoList.Application.Mapping;
using ToDoList.Application.Validators;
using ToDoList.Infrastructure;
using ToDoList.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


//-----------------------------------------------------------------------------


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ToDoListDb>(options => options.UseSqlServer(connectionString));


//------------------------------------------------------------------------------------


builder.Services.AddScoped<ITaskService, TaskService>();

//---------------------------------------------------------------------------------------
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<UserTaskProfile>());

//-----------------------------------------------------------------------------------------

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserTaskDtoValidator>();
//--------------------------------------------------------------------------------------------



builder.Services.AddAuthorization();
//----------------------------------------------------------------------------------------------
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseMiddleware<ErrorHandleMiddleware>();

app.MapControllers();


app.Run();
