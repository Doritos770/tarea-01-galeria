namespace Galeria_De_Fotos.Models
{
    public class ResumenAlbumResponse
    {
        public int AlbumId { get; set; }
        public int TotalFotos { get; set; }
        public List<string> Muestras { get; set; }
        public string PrimeraFoto { get; set; }
    }
}
