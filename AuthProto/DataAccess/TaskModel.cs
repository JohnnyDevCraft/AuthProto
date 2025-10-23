using AuthProto.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthProto.DataAccess;

public static class ModelExtensions
{
    public static ModelBuilder AddTaskModel(this ModelBuilder mb)
    {

        mb.Entity<TaskItem>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.User)
                .WithMany(e => e.Tasks)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        return mb;
    }
}
