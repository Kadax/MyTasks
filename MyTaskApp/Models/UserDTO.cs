namespace MyTaskApp.Models;

public class UserDTO
{
    public string? name { get; set; }
    public DateTime? expirationDate { get; set; }
    public string? email { get; set; }
    public List<string>? roles { get; set; }
}
