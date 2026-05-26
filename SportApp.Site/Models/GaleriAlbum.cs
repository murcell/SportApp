namespace AkkoySporWeb.Models;

public class GaleriAlbum
{
    public string AlbumAdi { get; set; } = "";
    public string Kapak { get; set; } = "";
    public List<GaleriFoto> Fotograflar { get; set; } = [];
}

public class GaleriFoto
{
    public string Dosya { get; set; } = "";
    public string Aciklama { get; set; } = "";
}
