using tl2_tp4_2025_BautistaAlvarez.Models;
using Microsoft.AspNetCore.Mvc;

namespace tl2_tp4_2025_BautistaAlvarez.Controllers {

    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private Cadeteria cadeteria;
        private AccesoADatosCadeteria ADCadeteria;
        private AccesoADatosCadetes ADCadetes;
        private AccesoADatosPedidos ADPedidos;
        private AccesoADatosInforme ADInforme;//esto lo agrego yo para generar informe

        public ClienteController()
        {//constructor, se inicia cuando se empieza el proyecto, cadeteria se va llenando con los datos de los json
            ADCadeteria = new AccesoADatosCadeteria();
            ADCadetes = new AccesoADatosCadetes();//inicializo los objetos para usar sus funciones
            ADPedidos = new AccesoADatosPedidos();

            ADInforme = new AccesoADatosInforme();

            cadeteria = ADCadeteria.Obtener();
            cadeteria.SetListaCadetes(ADCadetes.Obtener());
            cadeteria.SetListaPedidos(ADPedidos.Obtener());
        }
        /* //tp4 cargar
        private AccesoADatosJason accesoADatosJason;
        private string pathCadeteria;
        private string pathCadetes;
        public ClienteController()//constructor de la clase, al iniciar la api esta construye el controller y proporciona estos datos
        {
            accesoADatosJason = new AccesoADatosJason();
            pathCadeteria = @"data\cadeteria.json";
            pathCadetes = @"data\cadetes.json";
        }

        [HttpGet]
        public IActionResult GetCadeteria() //los cargo
        {
            Cadeteria cadeteria = accesoADatosJason.CargarCadeteria(pathCadeteria);
            return Ok(cadeteria);
        }tp4 */
        /*
        public static List<Cliente> Clientes = new List<Cliente>
        {
            new Cliente("Javier", "San Miguel",3815672121, "Cerca de la plaza"),
            new Cliente("Eren", "Yerba Buena",3817211213, "Frente a la escuela"),
            new Cliente("Mikasa", "Tafí Viejo",3817714256, "Barrio Norte"),
        };

        public static List<Cadete> cadetes = new List<Cadete>
        {
            new Cadete(1,"Levi", "San Miguel",3815527789),
            new Cadete(2,"Armin", "Yerba Buena",3815644521)
        };
        public static List<Pedido> pedidos = new List<Pedido>
        {
            new Pedido(1,"Celu",Clientes[0]),
            new Pedido(2,"Reloj",Clientes[1]),
            new Pedido(3,"Caja",Clientes[2]),

        };

        public static Cadeteria cadeteria = new Cadeteria("Cadeteria YB", 3812234546, cadetes);
*/

        [HttpGet("cadetes")]
        public IActionResult GetCadetes()
        {
            //Cadeteria cadeteria = accesoADatosJason.CargarCadeteria(pathCadeteria); //leo el archivo

            return Ok(cadeteria.Listado);
        }
        [HttpGet("pedidos")]
        public IActionResult GetPedidos()
        {
            //Cadeteria cadeteria = accesoADatosJason.CargarCadeteria(pathCadeteria); //leo el archivo
            return Ok(cadeteria.ListaPedidos);
        }

        [HttpGet("informe")]//revisar
        public IActionResult GetInforme()
        {
            //Cadeteria cadeteria = accesoADatosJason.CargarCadeteria(pathCadeteria); //leo el archivo
            Informe informe = cadeteria.GenerarInforme();
            ADInforme.Guardar(informe);
            return Ok(informe);
        }

        [HttpPost("agregar")]
        public IActionResult AgregarPedido(Pedido pedido) //parece que aqui hay que pasar los datos del pedido y no un dato del tipo pedido
        {
            //Cadeteria cadeteria = accesoADatosJason.CargarCadeteria(pathCadeteria); //leo el archivo
            if (pedido == null)
                return BadRequest("Pedido invalido");

            if (cadeteria.ListaPedidos.Any(p => p.Nro == pedido.Nro))
                return BadRequest("Ya existe el pedido");

            cadeteria.AgregarPedido(pedido); //esto ademas de agregar pedido, le da su numero de pedido, el estado y cadete correspondiente (iniciado en 0 o null)

            ADPedidos.Guardar(cadeteria.ListaPedidos);
            //accesoADatosJason.GuardarCadeteria(pathCadeteria,cadeteria);
            return Created($"api/cliente/pedidos/{pedido.Nro}", pedido);
        }

        [HttpPut("asignar")]//revisar
        public IActionResult AsignarPedido(int idPedido, int idCadete)
        {
            //Cadeteria cadeteria = accesoADatosJason.CargarCadeteria(pathCadeteria); //leo el archivo
            var pedido = cadeteria.ListaPedidos.FirstOrDefault(p => p.Nro == idPedido);
            var cadete = cadeteria.Listado.FirstOrDefault(c => c.Id == idCadete);

            if (cadete == null)
                return NotFound("Cadete no encontrado");
            if (pedido == null)
                return NotFound("Pedido no encontrado");
            if (pedido.Cadete != null)
                return BadRequest("Este pedido ya tiene un cadete");

            cadeteria.AsignarCadeteAPedido(idCadete, idPedido);
            //accesoADatosJason.GuardarCadeteria(pathCadeteria,cadeteria);
            ADPedidos.Guardar(cadeteria.ListaPedidos); //guardo la lista de pedidos en el json de pedidos
            return Ok(pedido);
        }
        [HttpPut("cambiarEstado")]
        public IActionResult CambiarEstadoPedido(int idPedido, int nuevoEstado)
        {
            //Cadeteria cadeteria = accesoADatosJason.CargarCadeteria(pathCadeteria); //leo el archivo
            if (!Enum.IsDefined(typeof(EstadoPedido), nuevoEstado))//compruebo si el int es valido para mi enum
                return BadRequest("Estado invalido");
            var pedido = cadeteria.ListaPedidos.FirstOrDefault(p => p.Nro == idPedido);

            if (pedido == null)
                return NotFound("Pedido no encontrado");

            pedido.CambiarEstado((EstadoPedido)nuevoEstado);//le paso un enum del tipo para el cambio
            //accesoADatosJason.GuardarCadeteria(pathCadeteria, cadeteria);
            ADPedidos.Guardar(cadeteria.ListaPedidos);
            return Ok(pedido);
        }

        [HttpPut("cambiarCadete")]
        public IActionResult CambiarCadetePedido(int idPedido, int idNuevoCadete)
        {
            //Cadeteria cadeteria = accesoADatosJason.CargarCadeteria(pathCadeteria); //leo el archivo
            var pedido = cadeteria.ListaPedidos.FirstOrDefault(p => p.Nro == idPedido);
            var cadete = cadeteria.Listado.FirstOrDefault(c => c.Id == idNuevoCadete);

            if (pedido == null)
                return NotFound("Pedido no encontrado");
            if (pedido.Cadete == null)
                return BadRequest("Este pedido no tiene cadete asignado");
            if (cadete == null)
                return NotFound("Cadete no encontrado");

            cadeteria.ReasignarPedido(idPedido, idNuevoCadete);
            //accesoADatosJason.GuardarCadeteria(pathCadeteria, cadeteria);
            ADPedidos.Guardar(cadeteria.ListaPedidos);
            return Ok(pedido);
        }
        
    }
}

