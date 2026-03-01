using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;
using System.Text.Json;

namespace Galeria_De_Fotos.Controllers
{
    [Route("api/[controller]")]
    //[Route("api/fotos")]
    [ApiController]
    public class FotosController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        public FotosController()
        {
            _httpClient = new();
            _httpClient.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/photos");
            // Configuración para JSON (ignorar mayúsculas/minúsculas)

        }

        public async Task<List<Models.Fotos>?> ObtenerFotosPorAlbum(int albumId)
        {
            var url = $"https://jsonplaceholder.typicode.com/photos?albumId={albumId}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            var fotos = JsonSerializer.Deserialize<List<JsonElement>>(json);

            if (fotos == null || fotos.Count == 0) return null;

            return fotos.Select(f => new Models.Fotos
            {
                Id = f.GetProperty("id").GetInt32(),
                Titulo = f.GetProperty("title").GetString()!,
                AlbumId = f.GetProperty("albumId").GetInt32(),
                UrlCompleta = f.GetProperty("url").GetString()!,
                Miniatura = f.GetProperty("thumbnailUrl").GetString()!,
                Tamanio = "Completa"
            }).ToList();
        }

        //GET EJERCICIO 1
        [HttpGet("album/{albumId}")]
        public async Task<IActionResult> GetFotosPorAlbum(int albumId)
        {
            if (albumId > 50)
            {
                return BadRequest(new
                {
                    mensaje = "albumId inválido.",
                    sugerencia = "El valor debe estar entre 1 y 100."
                });
            }

            var fotos = await ObtenerFotosPorAlbum(albumId);

            if (fotos == null || albumId < 1)
            {
                return NotFound(new
                {
                    mensaje = "No se encontraron fotos para este id.",
                    sugerencia = "Intenta con otro albumId entre 1 y 100."
                });
            }

            var respuesta = new Models.TotalRespuesta
            {
                AlbumId = albumId,
                TotalFotos = fotos.Count,
                Fotos = fotos
            };

            return Ok(respuesta);
        }
        //GET /api/fotos/aleatoria

        [HttpGet("aleatoria")]
        public async Task<IActionResult> GetFotoAleatoria()
        {
            Random random = new Random();
            for(int i=0; i < 3; i++)
            {
                int idAleatorio = random.Next(1, 5001);

                var respuesta = await _httpClient.GetAsync($"https://jsonplaceholder.typicode.com/photos/{idAleatorio}");
               //para ver el error 503
               //var respuesta = await _httpClient.GetAsync($"https://jsonplaceholder.typicode.com/invalido/{idAleatorio}");

                if (respuesta.IsSuccessStatusCode)
                {
                    var json = await respuesta.Content.ReadAsStringAsync();
                    var foto = JsonSerializer.Deserialize<JsonElement>(json);

                    int albumId = foto.GetProperty("albumId").GetInt32();

                    return Ok(new
                    {
                        mensaje = "¡Foto del día!",
                        foto = new
                        {
                            id = foto.GetProperty("id").GetInt32(),
                            titulo = foto.GetProperty("title").GetString(),
                            albumId = foto.GetProperty("albumId").GetInt32(),
                            urlCompleta = foto.GetProperty("url").GetString(),
                            miniatura = foto.GetProperty("thumbnailUrl").GetString()
                        },
                        sugerencia = $"También puedes checar las fotos en el album: /api/fotos/album/{albumId}"
                    });
                }
            }
            return StatusCode(503, new { mensaje = "No se pudo obterner ninguna foto " });

        }

    }
}