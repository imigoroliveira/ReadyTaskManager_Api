namespace ready_taskmanager_API.Models.Responses;

public class LoginResponse
{
    public string Email { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}