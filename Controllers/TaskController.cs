using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using taskManager.Data;
using taskManager.Models;
using taskManager.Models.Entities;

namespace taskManager.Controllers
{
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public TasksController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddTaskViewModel viewModel)
        {
            var task = new TaskItem
            {
                Title = viewModel.Title,
                Description = viewModel.Description,
                IsCompleted = viewModel.IsCompleted,
                DueDate = viewModel.DueDate,
                Priority = viewModel.Priority
            };

            await dbContext.Tasks.AddAsync(task);
            await dbContext.SaveChangesAsync();

            return RedirectToAction("List");
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var tasks = dbContext.Tasks.ToList();

            return View(tasks);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var task = await dbContext.Tasks.FindAsync(id);
            return View(task);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TaskItem viewModel)
        {
            var task = await dbContext.Tasks.FindAsync(viewModel.Id);

            if (task != null)
            {
                task.Title = viewModel.Title;
                task.Description = viewModel.Description;
                task.IsCompleted = viewModel.IsCompleted;
                task.DueDate = viewModel.DueDate;
                task.Priority = viewModel.Priority;

                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("List");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(TaskItem viewModel)
        {
            var task = await dbContext.Tasks
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == viewModel.Id);

            if (task != null)
            {
                dbContext.Tasks.Remove(task);
                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("List");
        }
    }

}
