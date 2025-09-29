using System.Text.Json.Serialization;
namespace tl2_tp4_2025_BautistaAlvarez.Models{

    public class Cadeteria
    {
        public string Nombre { get; private set; }//asi deberia formarse para json, get y private set y luego jsonConstructor para indicarle al json como construirlo
        public long Telefono { get; private set; }
        public List<Cadete> Listado { get; private set; }
        public List<Pedido> ListaPedidos { get; private set; }
        /*
        [JsonInclude]//json include se usa cuando tenes parametros private
        private string nombre;
        [JsonInclude]
        private long telefono;
        [JsonInclude]
        private List<Cadete> listado;
        [JsonInclude]
        private List<Pedido> listaPedidos;
        public List<Cadete> Listado => listado;
        public List<Pedido> ListadoPedidos => listaPedidos;
        */
        public void SetListaCadetes(List<Cadete> Listado)
        {
            this.Listado = Listado;
        }

        public void SetListaPedidos(List<Pedido> ListaPedidos)
        {
            this.ListaPedidos = ListaPedidos;
        }

        //constructor
        [JsonConstructor]
        public Cadeteria(string nombre, long telefono, List<Cadete> listado, List<Pedido> listaPedidos)//los parametros de entrada deben ser igual a las propiedaes solo que en minusculas, si tengo Nombre debe llegar nombre
        {
            Nombre = nombre;
            Telefono = telefono;
            Listado = listado;
            ListaPedidos = listaPedidos ?? new List<Pedido>();//el ?? dice "si listadoPedidos es Null entonces pondria una lista vacia"
        }

        public Cadeteria()//constructor vacion obligatorio para leer Json
        {
            //listado = new List<Cadete>();//inicializo las listas ya que el archivo no brinda la lista
            ListaPedidos = new List<Pedido>();
        }

        //TP2

        public float JornalACobrar(int idCadete)
        {
            float cobroCadete = 0;
            const float MONTO_POR_ENVIO = 500;
            foreach (var pedido in ListaPedidos)//si el pedido no tiene cadete no hace nada
            {
                if (pedido.Cadete != null && pedido.Cadete.Id == idCadete && pedido.Estado == EstadoPedido.Entregado)
                {
                    cobroCadete += MONTO_POR_ENVIO;
                }
            }
            return cobroCadete;
        }

        public void AsignarCadeteAPedido(int idCadete, int idPedido)
        {
            var cadeteAAsignar = Listado.FirstOrDefault(c => c.Id == idCadete);
            foreach (var pedido in ListaPedidos)
            {
                if (pedido.Nro == idPedido)
                {
                    pedido.SetCadete(cadeteAAsignar);
                }
            }
        }

        //TP2

        public Informe GenerarInforme()
        {
            List<InformeCadete> listadoInforme = new List<InformeCadete>();//tp4
            float montoTotal = 0, montoPorCadete;
            int TotalEnvios = 0, cantCadetes = Listado.Count;
            foreach (var cadete in Listado)
            {
                int envioPorCadete = 0;
                montoPorCadete = JornalACobrar(cadete.Id);
                foreach (var pedido in ListaPedidos)
                {
                    if (pedido.Cadete != null && pedido.Cadete.Id == cadete.Id && pedido.Estado == EstadoPedido.Entregado)
                    {//si el pedido no tiene cadete no se hace la suma
                        envioPorCadete++;
                        TotalEnvios++;
                    }
                }
                montoTotal += montoPorCadete;
                //tp3

                //informe += $"Total de envios del cadete {cadete.Nombre}: {envioPorCadete}, paga de ${montoPorCadete}";
                listadoInforme.Add(new InformeCadete(cadete.Nombre, envioPorCadete, montoPorCadete));
            }
            float promedio = (float)TotalEnvios / cantCadetes;

            //informe += $"El promedio de envios de cadetes es: {promedio}";
            //informe += $"El total de envios: {TotalEnvios} con un total de {montoTotal}";
            Informe info = new Informe(TotalEnvios, montoTotal, promedio, listadoInforme);
            return info;
        }

        public void ReasignarPedido(int numeroPedido, int idCadeteNuevo)
        {

            var pedidoBuscado = ListaPedidos.FirstOrDefault(p => p.Nro == numeroPedido);//busco el pedido
            if (pedidoBuscado == null) return;//si no encuentro hago return
            var cadeteBuscado = Listado.FirstOrDefault(c => c.Id == idCadeteNuevo);//busco cadete
            if (cadeteBuscado == null) return;

            pedidoBuscado.SetCadete(cadeteBuscado);//del pedido uso la funcion setcadete para asignarle el nuevo cadete


        }
        //tp3
        public string MostrarCadetes()
        {
            string Cadetes = "Listado de nombre e Id de los cadetes";
            foreach (var cadete in Listado)
            {
                Cadetes += $"Nombre: {cadete.Nombre} ID {cadete.Id}";
            }
            return Cadetes;
        }

        public void AgregarPedido(Pedido pedido)
        {
            pedido.CambiarEstado(EstadoPedido.Pendiente);//aseguro que cuando llegue el pedido este en pendiente
            pedido.VaciarCadete();//hago null al cadete ya que es nuevo
            int nroPedidoNuevo = (ListaPedidos.Any() ? ListaPedidos.Max(p => p.Nro) : 0) + 1;//pregunto si el listado de pedidos tiene algun elemento con any, si tiene un elemento devuelvo el numero maximo de nroPedido o sino : 0 y luego + 1, "El ternario (condición ? valorSiTrue : valorSiFalse)"
            pedido.AsignarNroPedido(nroPedidoNuevo);//le asigno el numero nuevo
            ListaPedidos.Add(pedido);//lo agrego a la lista
        }
    }
}