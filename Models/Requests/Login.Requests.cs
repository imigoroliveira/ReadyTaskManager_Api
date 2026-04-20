namespace ready_taskmanager_API.Models.Requests;

public class LoginRequest
{
    public string Login { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}