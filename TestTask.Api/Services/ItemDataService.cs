using System.Xml.Linq;
using TestTask.Api.Models;

namespace TestTask.Api.Services;

public interface IItemDataService
{
    IEnumerable<ItemDto> Search(SearchCriteriaDto criteria);
    ItemDto? GetById(int id);
}

public class ItemDataService : IItemDataService
{
    private readonly IWebHostEnvironment _env;
    private string XmlPath => Path.Combine(_env.ContentRootPath, "Data", "Items.xml");

    public ItemDataService(IWebHostEnvironment env) => _env = env;

    private XDocument Load() => File.Exists(XmlPath) ? XDocument.Load(XmlPath) : new XDocument(new XElement("Items"));

    private static ItemDto ToItem(XElement e) => new()
    {
        Id = (int)e.Element("Id")!,
        Title = (string?)e.Element("Title") ?? "",
        Category = (string?)e.Element("Category") ?? "",
        Description = (string?)e.Element("Description") ?? "",
        Author = (string?)e.Element("Author") ?? "",
        Year = (int)e.Element("Year")!
    };

    public IEnumerable<ItemDto> Search(SearchCriteriaDto c)
    {
        var doc = Load();
        foreach (var e in doc.Root?.Elements("Item") ?? Enumerable.Empty<XElement>())
        {
            var title = (string?)e.Element("Title") ?? "";
            var cat = (string?)e.Element("Category") ?? "";
            var author = (string?)e.Element("Author") ?? "";
            var y = e.Element("Year") != null ? (int)e.Element("Year")! : 0;
            if (!string.IsNullOrWhiteSpace(c.Title) && !title.Contains(c.Title, StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrWhiteSpace(c.Category) && !cat.Contains(c.Category, StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrWhiteSpace(c.Author) && !author.Contains(c.Author, StringComparison.OrdinalIgnoreCase)) continue;
            if (c.Year.HasValue && y != c.Year) continue;
            yield return ToItem(e);
        }
    }

    public ItemDto? GetById(int id)
    {
        var el = Load().Root?.Elements("Item").FirstOrDefault(e => (int)e.Element("Id")! == id);
        return el != null ? ToItem(el) : null;
    }
}
