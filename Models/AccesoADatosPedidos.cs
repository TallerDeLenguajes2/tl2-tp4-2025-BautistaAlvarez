using System.Text.Json;

namespace tl2_tp4_2025_BautistaAlvarez.Models
{
    public class AccesoADatosPedidos{
        public List<Pedido> Obtener(){
            string rutaArchivo = "data/pedidos.json";

            if (!File.Exists(rutaArchivo))
            {
                return new List<Pedido>();//si no existe el archivo devuelvo una lista de pedidos vacia
            }

            string json = File.ReadAllText(rutaArchivo);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Pedido>();//devuelvo una lista vacia si el json esta vacio o el archivo existe pero no tiene nada
            }

            var opcion = new JsonSerializerOptions{PropertyNameCaseInsensitive = true};
            return JsonSerializer.Deserialize<List<Pedido>>(json, opcion);
        }
        public void Guardar(List<Pedido> listaPedido){
            string rutaArchivo = "data/pedidos.json";
            var opcion = new JsonSerializerOptions{WriteIndented = true};//opcion para darle un orden al json
            var json = JsonSerializer.Serialize(listaPedido,opcion);
            File.WriteAllText(rutaArchivo,json);
        }
    }    
}