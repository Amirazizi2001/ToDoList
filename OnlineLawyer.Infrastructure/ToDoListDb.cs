using Microsoft.EntityFrameworkCore;
using ToDoList.Domain.Entites;
using ToDoList.Infrastructure.Configurations;

namespace ToDoList.Infrastructure;

public class ToDoListDb:DbContext
{
    public DbSet<UserTask> UserTasks=>Set<UserTask>();
    public ToDoListDb(DbContextOptions<ToDoListDb> options):base(options)
    {
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserTaskConfiguration).Assembly);
    }
}
