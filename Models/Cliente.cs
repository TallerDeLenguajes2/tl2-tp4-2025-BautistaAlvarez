namespace tl2_tp4_2025_BautistaAlvarez.Models{

    public class Cliente
    {

        public string Nombre { get; private set; }
        public string Direccion { get; private set; }
        public long Telefono { get; private set; }
        public string DatosRefDireccion { get; private set; }
        /*
        private string nombre;
        private string direccion;
        private int telefono;
        private string datosRefDireccion;

        public string Direccion => direccion;//public para obtener los datos de los campos privados
        public string Nombre => nombre;
        public int Telefono => telefono;*/

        public Cliente(string nombre, string direccion, long telefono, string datosRefDireccion)
        {
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
            DatosRefDireccion = datosRefDireccion;
        }
    }
}