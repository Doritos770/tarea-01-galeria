using Galeria_De_Fotos.Models;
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

        public async Task<List<Fotos>?> ObtenerFotosPorAlbum(int albumId)
        {
            var url = $"https://jsonplaceholder.typicode.com/photos?albumId={albumId}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            var fotos = JsonSerializer.Deserialize<List<JsonElement>>(json);

            if (fotos == null || fotos.Count == 0) return null;

            return fotos.Select(f => new Fotos
            {
                Id = f.GetProperty("id").GetInt32(),
                Titulo = f.GetProperty("title").GetString()!,
                AlbumId = f.GetProperty("albumId").GetInt32(),
                UrlCompleta = f.GetProperty("url").GetString()!,
                Miniatura = f.GetProperty("thumbnailUrl").GetString()!,
                Tamanio = "Completa"
            }).ToList();
        }

//-------------------------------------------------------------------------------------------
        //GET /api/fotos/aleatoria/album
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



//-------------------------------------------------------------------------------------------
        //2
        // GET /api/fotos/buscar/{palabra}
        [HttpGet("buscar/{palabra}")]
        public async Task<ActionResult<BusquedaResponse>> GetBuscarFotos(string palabra)
        {
            // 1. Validar que se proporcionó la palabra
            if (string.IsNullOrWhiteSpace(palabra))
            {
                return BadRequest(new
                {
                    error = "Debe proporcionar una palabra para buscar",
                    mensaje = "La palabra es requerida en la URL"
                });
            }

            try
            {
                // 2. Obtener TODAS las fotos (5000 registros)
                var response = await _httpClient.GetAsync("https://jsonplaceholder.typicode.com/photos");

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(500, new { error = "Error al obtener las fotos del servicio externo" });
                }

                var json = await response.Content.ReadAsStringAsync();
                var todasLasFotos = JsonSerializer.Deserialize<List<JsonElement>>(json);

                if (todasLasFotos == null || todasLasFotos.Count == 0)
                {
                    return NotFound(new { mensaje = "No se encontraron fotos" });
                }

                // 3. Filtrar las fotos
                var fotosFiltradas = todasLasFotos
                    .Where(f => f.GetProperty("title").GetString()?.IndexOf(palabra, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                // 4. Crear las fotos destacadas (limitado a 20)
                var fotosDestacadas = fotosFiltradas
                    .Take(20)
                    .Select(f =>
                    {
                        string titulo = f.GetProperty("title").GetString() ?? "";
                        string tituloDestacado = titulo;

                        int posicion = titulo.IndexOf(palabra, StringComparison.OrdinalIgnoreCase);
                        if (posicion >= 0)
                        {
                            string palabraEnTitulo = titulo.Substring(posicion, palabra.Length);
                            tituloDestacado = titulo.Replace(palabraEnTitulo, $"**{palabraEnTitulo}**", StringComparison.OrdinalIgnoreCase);
                        }

                        return new FotoBusqueda
                        {
                            Id = f.GetProperty("id").GetInt32(),
                            Titulo = titulo,
                            TituloDestacado = tituloDestacado,
                            AlbumId = f.GetProperty("albumId").GetInt32(),
                            Miniatura = f.GetProperty("thumbnailUrl").GetString() ?? ""
                        };
                    })
                    .ToList();

                // 5. Preparar la respuesta
                var respuesta = new BusquedaResponse
                {
                    PalabraBuscada = palabra,
                    TotalEncontradas = fotosFiltradas.Count,
                    TotalMostradas = fotosDestacadas.Count,
                    Fotos = fotosDestacadas
                };

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error interno del servidor",
                    mensaje = ex.Message
                });
            }
        }

//-------------------------------------------------------------------------------------------
        //3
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


        //-------------------------------------------------------------------------------------------

        //4
        // GET /api/fotos/album/{albumId}/resumen
        [HttpGet("album/{albumId}/resumen")]
        public async Task<ActionResult<ResumenAlbumResponse>> GetResumenAlbum(int albumId)
        {
            try
            {
                // 1. Validar que el albumId sea válido
                if (albumId < 1 || albumId > 100)
                {
                    return BadRequest(new
                    {
                        mensaje = "albumId inválido.",
                        sugerencia = "El valor debe estar entre 1 y 100."
                    });
                }

                // 2. Usar tu método existente para obtener fotos por álbum
                var fotos = await ObtenerFotosPorAlbum(albumId);

                // 3. Verificar si el álbum existe (tiene fotos)
                if (fotos == null || fotos.Count == 0)
                {
                    return NotFound(new
                    {
                        mensaje = $"No se encontró el álbum con ID {albumId}",
                        sugerencia = "Intenta con otro albumId entre 1 y 100."
                    });
                }

                // 4. Preparar la respuesta usando la clase tipada
                var respuesta = new ResumenAlbumResponse
                {
                    AlbumId = albumId,
                    TotalFotos = fotos.Count,
                    Muestras = fotos.Take(5).Select(f => f.Miniatura).ToList(),
                    PrimeraFoto = fotos.FirstOrDefault()?.UrlCompleta ?? ""
                };

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error interno del servidor",
                    mensaje = ex.Message
                });
            }
        }

    }
}