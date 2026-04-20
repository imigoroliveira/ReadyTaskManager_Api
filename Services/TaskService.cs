using ready_taskmanager_API.Data;
using ready_taskmanager_API.Models;
using ready_taskmanager_API.Models.Requests;
using Microsoft.EntityFrameworkCore;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TaskEntity> CreateAsync(TaskRequest request, int userId)
    {
        var task = new TaskEntity
        {
            Title = request.Title,
            Description = request.Description,
            Type = request.Type,
            UserId = userId
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return task;
    }

    public async Task<List<TaskEntity>> GetAllAsync(int userId)
    {
        return await _context.Tasks
     .Where(t => t.UserId == userId)
     .ToListAsync();
    }

    public async Task<TaskEntity?> GetByIdAsync(int id, int userId)
    {
        return await _context.Tasks
    .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }

    public async Task<TaskEntity?> UpdateAsync(int id, TaskRequest request, int userId)
    {
        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null)
            return null;

        task.Title = request.Title;
        task.Description = request.Description;
        task.Type = request.Type;

        await _context.SaveChangesAsync();

        return task;
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null)
            return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return true;
    }
}