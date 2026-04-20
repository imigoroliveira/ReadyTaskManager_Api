using ready_taskmanager_API.Models.Requests;
using ready_taskmanager_API.Models.Responses;

namespace ready_taskmanager_API.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
}