using System.Text.Json;

namespace tl2_tp4_2025_BautistaAlvarez.Models
{
    public class AccesoADatosInforme
    {
        public void Guardar(Informe info)
        {
            string rutaArchivo = "data/informe.json";
            var opcion = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(info, opcion);
            File.WriteAllText(rutaArchivo,json);
        }
    }
}