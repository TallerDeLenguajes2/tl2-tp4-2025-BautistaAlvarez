using System.Text.Json.Serialization;
namespace tl2_tp4_2025_BautistaAlvarez.Models
{
    public class Cadete
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public long Telefono { get; set; }
        /*
        [JsonInclude] //podria poner public int Id { get; private set; } en cada atributo pero como esta en private utilizo JsonInclude
        private int id;
        [JsonInclude]
        private string nombre;
        [JsonInclude]
        private string direccion;
        [JsonInclude]
        private int telefono;

        public int Id => id;
        public string Nombre => nombre;
*/

        //Constructor

        public Cadete(int id, string nom, string direcc, long tel)
        {
            this.Id = id;
            Nombre = nom;
            Direccion = direcc;
            Telefono = tel;
        }

        //constructor obligatorio para JsonSerializer
        public Cadete()//aqui el archivo me proporciona todos los datos y tampoco tengo lista que inicializar
        {
            
        }


        
    }
}
