namespace Galeria_De_Fotos.Models
{
    public class TotalRespuesta
    {
        public int AlbumId { get; set; }
        public int TotalFotos { get; set; }
        public List<Fotos> Fotos { get; set; }
    }
}
