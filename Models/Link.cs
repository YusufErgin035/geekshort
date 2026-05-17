
namespace webApp.Models;

public class Link
{
    public int Id { get; set; }
    public required string URL { get; set; }
    public string? shortlink { get; set; }
    public string? ApplicationUserId { get; set; }
    public DateTime ExpireAt { get; set; }
}

