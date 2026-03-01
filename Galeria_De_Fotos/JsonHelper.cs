using System.Text.Json;
using System.Text.Json.Serialization;

namespace Galeria_De_Fotos
{
    public static class JsonHelper
    {
        public static string ToJson(object obj)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                //DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            return JsonSerializer.Serialize(obj, options);
        }
    }
    //convierte en un formato mas lindo, tipo que este identado
    
}
