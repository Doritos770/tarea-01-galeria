namespace Galeria_De_Fotos.Models
{

    public class FotoBusqueda
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string TituloDestacado { get; set; }
        public int AlbumId { get; set; }
        public string Miniatura { get; set; }
    }
}