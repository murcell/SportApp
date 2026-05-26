namespace AkkoySporWeb.Models;

public class Haber
{
    public int Id { get; set; }
    public string Baslik { get; set; } = "";
    public string Tarih { get; set; } = "";
    public string Ozet { get; set; } = "";
    public string Gorsel { get; set; } = "";
}
