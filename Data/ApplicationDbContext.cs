using Microsoft.EntityFrameworkCore;
using taskManager.Models.Entities;

namespace taskManager.Data
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base (options)
        {

        }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}
