namespace TestTask.Api.Models;

public class ItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public string Author { get; set; } = "";
    public int Year { get; set; }
}
