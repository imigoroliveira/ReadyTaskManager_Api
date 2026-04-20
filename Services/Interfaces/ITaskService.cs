using ready_taskmanager_API.Models;
using ready_taskmanager_API.Models.Requests;

public interface ITaskService
{
    Task<TaskEntity> CreateAsync(TaskRequest request, int userId);
    Task<List<TaskEntity>> GetAllAsync(int userId);
    Task<TaskEntity?> GetByIdAsync(int id, int userId);
    Task<TaskEntity?> UpdateAsync(int id, TaskRequest request, int userId);
    Task<bool> DeleteAsync(int id, int userId);
}