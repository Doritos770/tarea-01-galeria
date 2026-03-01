namespace Galeria_De_Fotos.Models

{
    public class Fotos
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public int AlbumId { get; set; }
        public string UrlCompleta { get; set; }
        public string Miniatura { get; set; }
        public string Tamanio { get; set; }
    }
    public class TotalRespuesta
    {
        public int AlbumId { get; set; }
        public int TotalFotos { get; set; }
        public List<Fotos> Fotos { get; set; }
    }
    
}
