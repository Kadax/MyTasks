namespace MyTaskApp.Models;

public class Status
{
    public int id { get; set; }
    public string? name { get; set; }
    public bool? isHidden { get; set; }
    public int? orderNumber { get; set; }
    public DateTime createAt { get; set; }
    public DateTime updateAt { get; set; }
}
