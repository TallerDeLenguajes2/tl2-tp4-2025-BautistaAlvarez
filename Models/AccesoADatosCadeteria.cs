using System.Text.Json;

namespace tl2_tp4_2025_BautistaAlvarez.Models
{
    public class AccesoADatosCadeteria{
        public Cadeteria Obtener(){
            string rutaArchivo = "data/cadeteria.json";
            string json = File.ReadAllText(rutaArchivo);
            var opciones = new JsonSerializerOptions {PropertyNameCaseInsensitive = true};
            return JsonSerializer.Deserialize<Cadeteria>(json,opciones);
        }
    }
}