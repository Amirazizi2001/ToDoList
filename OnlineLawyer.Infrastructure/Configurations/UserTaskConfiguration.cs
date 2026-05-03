using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoList.Domain.Entites;

namespace ToDoList.Infrastructure.Configurations;

public class UserTaskConfiguration : IEntityTypeConfiguration<UserTask>
{
    public void Configure(EntityTypeBuilder<UserTask> builder)
    {
        builder.Property(ut => ut.Title).IsRequired()
            .HasMaxLength(100);
        builder.Property(ut=>ut.Description).IsRequired()
            .HasMaxLength(900);
        builder.Property(ut => ut.IsCompleted).IsRequired();
        builder.Property(ut=>ut.DueDate).IsRequired();
    }
}
