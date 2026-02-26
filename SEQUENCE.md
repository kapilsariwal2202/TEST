# Test – Code-only flow (no menu choices)

Use **commands** to create the solution and project. Then create or replace the rest of the files with the code below.

---

## Step 1: Generate solution and project (run these commands)

Open a terminal in the folder where you want the project (e.g. `Desktop` or a new folder `TestTask`). Run:

```bash
dotnet new sln -n TestTask
dotnet new webapi -n TestTask.Api
dotnet sln add TestTask.Api/TestTask.Api.csproj
```

This creates **TestTask.sln** and **TestTask.Api/** (with Program.cs, .csproj, Properties, Controllers). You do **not** write the .sln file by hand.

Delete the template controller/model if present: **Controllers/WeatherForecastController.cs**, and **WeatherForecast.cs** (in project root if it exists).

---

## Folder layout (after Step 1 + following steps)

```
TestTask/
  TestTask.sln              ← from command
  TestTask.Api/
    TestTask.Api.csproj     ← from command, edit in Step 2
    Program.cs              ← from command, replace in Step 3
    Properties/launchSettings.json  ← from command, edit in Step 4
    Data/Items.xml          ← create Step 5
    Models/ItemDto.cs, SearchCriteriaDto.cs  ← create Step 6–7
    Services/ItemDataService.cs     ← create Step 8
    Controllers/ItemsController.cs  ← create Step 9 (replace template)
    wwwroot/index.html, css/app.css, js/app.js  ← create Step 10–12
```

---

## 2. Edit `TestTask.Api/TestTask.Api.csproj`

Path: **TestTask.Api/TestTask.Api.csproj**

Add the `<ItemGroup>` so the Data folder is copied to output. Set `TargetFramework` to `net8.0` or `net10.0` as needed.

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <RootNamespace>TestTask.Api</RootNamespace>
    <AssemblyName>TestTask.Api</AssemblyName>
    <OutputType>Exe</OutputType>
  </PropertyGroup>
  <ItemGroup>
    <None Include="Data\**\*" CopyToOutputDirectory="PreserveNewest" />
  </ItemGroup>
</Project>
```

(Use `net10.0` if you only have .NET 10 SDK.)

---

## 3. Create `TestTask.Api/Program.cs`

Path: **TestTask.Api/Program.cs**

```csharp
using TestTask.Api.Services;

var b = WebApplication.CreateBuilder(args);
b.Services.AddControllers();
b.Services.AddScoped<IItemDataService, ItemDataService>();

var app = b.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapFallbackToFile("index.html");
app.Run();
```

---

## 4. Create `TestTask.Api/Properties/launchSettings.json`

Path: **TestTask.Api/Properties/launchSettings.json**

```json
{"profiles":{"TestTask.Api":{"commandName":"Project","dotnetRunMessages":true,"launchBrowser":true,"launchUrl":"index.html","applicationUrl":"https://localhost:5001;http://localhost:5000","environmentVariables":{"ASPNETCORE_ENVIRONMENT":"Development"}}}}
```

---

## 5. Create `TestTask.Api/Data/Items.xml`

Path: **TestTask.Api/Data/Items.xml**

```xml
<?xml version="1.0" encoding="utf-8"?>
<Items>
  <Item>
    <Id>1</Id>
    <Title>Introduction to C# Programming</Title>
    <Category>Books</Category>
    <Description>A comprehensive guide to C# and .NET development.</Description>
    <Author>Jane Smith</Author>
    <Year>2023</Year>
  </Item>
  <Item>
    <Id>2</Id>
    <Title>ASP.NET Core Web API</Title>
    <Category>Books</Category>
    <Description>Building RESTful services with ASP.NET Core.</Description>
    <Author>John Doe</Author>
    <Year>2024</Year>
  </Item>
  <Item>
    <Id>3</Id>
    <Title>Frontend Web Development</Title>
    <Category>Books</Category>
    <Description>HTML, CSS and JavaScript fundamentals.</Description>
    <Author>Alice Johnson</Author>
    <Year>2023</Year>
  </Item>
</Items>
```

---

## 6. Create `TestTask.Api/Models/ItemDto.cs`

Path: **TestTask.Api/Models/ItemDto.cs**

```csharp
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
```

---

## 7. Create `TestTask.Api/Models/SearchCriteriaDto.cs`

Path: **TestTask.Api/Models/SearchCriteriaDto.cs**

```csharp
namespace TestTask.Api.Models;

public class SearchCriteriaDto
{
    public string? Title { get; set; }
    public string? Category { get; set; }
    public string? Author { get; set; }
    public int? Year { get; set; }
}
```

---

## 8. Create `TestTask.Api/Services/ItemDataService.cs`

Path: **TestTask.Api/Services/ItemDataService.cs**

```csharp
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
```

---

## 9. Create `TestTask.Api/Controllers/ItemsController.cs`

Path: **TestTask.Api/Controllers/ItemsController.cs**

```csharp
using Microsoft.AspNetCore.Mvc;
using TestTask.Api.Models;
using TestTask.Api.Services;

namespace TestTask.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly IItemDataService _svc;

    public ItemsController(IItemDataService svc) => _svc = svc;

    [HttpPost("search")]
    public IActionResult Search([FromBody] SearchCriteriaDto c) => Ok(_svc.Search(c ?? new SearchCriteriaDto()).ToList());

    [HttpGet("{id:int}")]
    public IActionResult Get(int id)
    {
        var item = _svc.GetById(id);
        return item == null ? NotFound() : Ok(item);
    }
}
```

---

## 10. Create `TestTask.Api/wwwroot/index.html`

Path: **TestTask.Api/wwwroot/index.html**

```html
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8" />
  <title>Items</title>
  <link rel="stylesheet" href="css/app.css" />
</head>
<body>
  <header class="header">
    <h1>Items</h1>
    <a href="#" id="lnkHome">Home</a> <a href="#" id="lnkSearch">Search</a>
  </header>
  <main>
    <section id="home" class="screen active">
      <h2>Welcome</h2>
      <p>Search and view items.</p>
      <a href="#" id="lnkGoSearch">Go to Search</a>
    </section>
    <section id="search" class="screen">
      <h2>Search</h2>
      <input id="txtTitle" placeholder="Title" />
      <input id="txtCategory" placeholder="Category" />
      <input id="txtAuthor" placeholder="Author" />
      <input id="txtYear" type="number" placeholder="Year" />
      <button id="btnSearch">Search</button>
      <div id="msg"></div>
      <table><thead><tr><th>Id</th><th>Title</th><th>Category</th><th>Author</th><th>Year</th><th></th></tr></thead>
      <tbody id="results"></tbody></table>
    </section>
    <section id="details" class="screen">
      <h2>Details</h2>
      <div id="detailMsg"></div>
      <div id="detailContent"></div>
      <button id="btnBack">Back to Search</button>
    </section>
  </main>
  <script src="js/app.js"></script>
</body>
</html>
```

---

## 11. Create `TestTask.Api/wwwroot/css/app.css`

Path: **TestTask.Api/wwwroot/css/app.css**

```css
* { box-sizing: border-box; }
body { font-family: sans-serif; margin: 0; padding: 1rem; }
.header { background: #0078d4; color: #fff; padding: 0.5rem 1rem; }
.header a { color: #fff; margin-right: 1rem; }
.screen { display: none; }
.screen.active { display: block; }
input, button { margin: 0.25rem; padding: 0.4rem; }
table { border-collapse: collapse; width: 100%; margin-top: 1rem; }
th, td { border: 1px solid #ccc; padding: 0.4rem; text-align: left; }
th { background: #eee; }
.card { background: #f9f9f9; padding: 1rem; margin: 1rem 0; max-width: 500px; }
```

---

## 12. Create `TestTask.Api/wwwroot/js/app.js`

Path: **TestTask.Api/wwwroot/js/app.js**

```javascript
(function () {
  function el(id) { return document.getElementById(id); }
  function show(screenId) {
    document.querySelectorAll('.screen').forEach(s => s.classList.remove('active'));
    el(screenId).classList.add('active');
  }
  function esc(s) { const d = document.createElement('div'); d.textContent = s; return d.innerHTML; }

  function home() { show('home'); }
  function search() {
    show('search');
    el('msg').innerHTML = '';
    el('results').innerHTML = '';
    doSearch();
  }
  function doSearch() {
    el('results').innerHTML = '<tr><td colspan="6">Loading...</td></tr>';
    fetch('/api/items/search', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        title: el('txtTitle').value.trim() || null,
        category: el('txtCategory').value.trim() || null,
        author: el('txtAuthor').value.trim() || null,
        year: el('txtYear').value.trim() ? parseInt(el('txtYear').value, 10) : null
      })
    })
    .then(r => r.json())
    .then(data => {
      if (!data.length) { el('results').innerHTML = '<tr><td colspan="6">No results.</td></tr>'; return; }
      el('results').innerHTML = data.map(i =>
        '<tr><td>' + i.id + '</td><td>' + esc(i.title) + '</td><td>' + esc(i.category) + '</td><td>' + esc(i.author) + '</td><td>' + i.year + '</td><td><a href="#" data-id="' + i.id + '">View</a></td></tr>'
      ).join('');
      el('results').querySelectorAll('a[data-id]').forEach(a => a.onclick = function (e) { e.preventDefault(); details(parseInt(this.dataset.id, 10)); });
    })
    .catch(() => { el('results').innerHTML = '<tr><td colspan="6">Error</td></tr>'; });
  }
  function details(id) {
    show('details');
    el('detailContent').innerHTML = 'Loading...';
    el('detailMsg').innerHTML = '';
    fetch('/api/items/' + id)
    .then(r => { if (r.status === 404) throw new Error('Not found'); return r.json(); })
    .then(item => {
      el('detailContent').innerHTML = '<div class="card"><h3>' + esc(item.title) + '</h3><p>' + esc(item.category) + ' · ' + esc(item.author) + ' · ' + item.year + '</p><p>' + esc(item.description) + '</p></div>';
    })
    .catch(() => { el('detailContent').innerHTML = ''; el('detailMsg').innerHTML = 'Not found'; });
  }

  el('lnkHome').onclick = e => { e.preventDefault(); home(); };
  el('lnkSearch').onclick = el('lnkGoSearch').onclick = e => { e.preventDefault(); search(); };
  el('btnSearch').onclick = e => { e.preventDefault(); doSearch(); };
  el('btnBack').onclick = e => { e.preventDefault(); search(); };
  home();
})();
```

---

## Build and run (by code / terminal)

From the **TestTask** folder (where `TestTask.sln` is):

```bash
dotnet restore
dotnet build
dotnet run --project TestTask.Api
```

Then open in browser: **http://localhost:5000** or **https://localhost:5001**

---

## Order summary

1. **Commands:** `dotnet new sln -n TestTask`, `dotnet new webapi -n TestTask.Api`, `dotnet sln add TestTask.Api/TestTask.Api.csproj`. Delete template controller/model.
2. Edit TestTask.Api.csproj (add Data copy).
3. Replace Program.cs.
4. Edit Properties/launchSettings.json (launchUrl).
5. Create Data/Items.xml.
6–7. Create Models/ItemDto.cs, SearchCriteriaDto.cs.
8. Create Services/ItemDataService.cs.
9. Create Controllers/ItemsController.cs.
10–12. Create wwwroot/index.html, css/app.css, js/app.js.
13. `dotnet restore`, `dotnet build`, `dotnet run --project TestTask.Api`.
