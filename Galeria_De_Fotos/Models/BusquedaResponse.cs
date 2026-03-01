namespace Galeria_De_Fotos.Models
{
    public class BusquedaResponse
    {
        public string PalabraBuscada { get; set; }
        public int TotalEncontradas { get; set; }
        public int TotalMostradas { get; set; }
        public List<FotoBusqueda> Fotos { get; set; }
    }
}
