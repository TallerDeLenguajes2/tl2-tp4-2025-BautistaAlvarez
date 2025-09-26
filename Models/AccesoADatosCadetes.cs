using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;

namespace tl2_tp4_2025_BautistaAlvarez.Models
{
    public class AccesoADatosCadetes{
        public List<Cadete> Obtener(){
            string rutaArchivo = "data/cadetes.json";
            string json = File.ReadAllText(rutaArchivo);
            var opcion = new JsonSerializerOptions{PropertyNameCaseInsensitive = true};
            return JsonSerializer.Deserialize<List<Cadete>>(json,opcion);
        }
    }
}