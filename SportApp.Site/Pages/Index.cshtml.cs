using System.Text.Json;
using AkkoySporWeb.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AkkoySporWeb.Pages;

public class IndexModel : PageModel
{
    private readonly IWebHostEnvironment _env;

    public List<Haber> Haberler { get; set; } = [];
    public List<Basari> Basarilar { get; set; } = [];
    public List<GaleriAlbum> Galeri { get; set; } = [];

    public IndexModel(IWebHostEnvironment env) => _env = env;

    public void OnGet()
    {
        var dataPath = Path.Combine(_env.WebRootPath, "data");

        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        Haberler = JsonSerializer.Deserialize<List<Haber>>(
            System.IO.File.ReadAllText(Path.Combine(dataPath, "haberler.json")), jsonOptions) ?? [];

        Basarilar = JsonSerializer.Deserialize<List<Basari>>(
            System.IO.File.ReadAllText(Path.Combine(dataPath, "basarilar.json")), jsonOptions) ?? [];

        Galeri = JsonSerializer.Deserialize<List<GaleriAlbum>>(
            System.IO.File.ReadAllText(Path.Combine(dataPath, "galeri.json")), jsonOptions) ?? [];
    }
}
