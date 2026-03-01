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

    
}
