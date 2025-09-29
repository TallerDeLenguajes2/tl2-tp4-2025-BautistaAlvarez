using System.Globalization;
using System.Text.Json.Serialization;
namespace tl2_tp4_2025_BautistaAlvarez.Models
{

    public class Pedido
    {
        public int Nro { get; private set; }
        public string Obs { get; private set; }
        public Cliente Cliente { get; private set; }
        public EstadoPedido Estado { get; private set; }
        public Cadete? Cadete { get; private set; }//poniendo el signo ?, marco que esa propiedad puede ser null para asi poder subir un pedido sin cadete
        /*
        private int nro;
        private string obs;
        private Cliente client;
        private EstadoPedido estado; //enum para el estado
        private Cadete cadete;

        public EstadoPedido Estado => estado;
        public int Nro => nro;
        public string Obs => obs;
        public Cliente Cliente => client;
        public Cadete Cadete => cadete;
        */


        public void SetCadete(Cadete cadet)
        {//metodo publico para setear el valor privado
            Cadete = cadet;
        }

        //constructor
        [JsonConstructor]//con el ? le digo "Está bien si en el JSON no viene esta propiedad o viene en null, aceptalo", puede llegar con valor o null
        public Pedido(int nro, string obs, Cliente cliente, EstadoPedido estado, Cadete? cadete)//los parametros de entradas deben ser iguales a los parametros de las props, en minisculas
        {
            Nro = nro;
            Obs = obs;
            Cliente = cliente;
            Estado = estado;
            Cadete = cadete;
        }

        //tp4
        public Pedido()
        {
            Estado = EstadoPedido.Pendiente;
            Cadete = null;
        }
        //tp3
        public string VerDireccionCliente()
        {
            return $"{Cliente.Direccion}";
        }

        public string VerDatosCliente()
        {
            return $"Nombre: {Cliente.Nombre}, Tel: {Cliente.Telefono} y direccion: {Cliente.Direccion}";
        }

        public void CambiarEstado(EstadoPedido estadoNuevo)
        {
            Estado = estadoNuevo;
            /*if (Estado == EstadoPedido.Pendiente)
            {
                Estado = EstadoPedido.Entregado;
            }
            else
            {
                Estado = EstadoPedido.Pendiente;
            }*/
        }

        public void VaciarCadete()
        {
            Cadete = null;
        }
        public void AsignarNroPedido(int num)
        {
            Nro = num;
        }

    }
    public enum EstadoPedido { Pendiente, Entregado }
}