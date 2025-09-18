using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
namespace tl2_tp4_2025_BautistaAlvarez.Models{

    public interface IAccesoADatos
    {
        List<Cadete> CargarCadetes(string rutaArchivo);//metodos representativos de la interfaz
        Cadeteria CargarCadeteria(string rutaArchivo);
    }

    public class AccesoADatosCSV : IAccesoADatos
    {
        public List<Cadete> CargarCadetes(string rutaArchivo)//si o si coloco los mismo metodos
        {
            //leer cadetes
            var cadetes = new List<Cadete>();//inicio lista
            string[] lineasCadetes = File.ReadAllLines(rutaArchivo);//separo las lineas en un array
            foreach (var linea in lineasCadetes)
            {
                string[] datos = linea.Split(';');//datos los separo por ;
                int id = int.Parse(datos[0]); //lo paso de string a int con .Parse pero debo estar seguro que llegara un int
                string nom = datos[1];
                string dire = datos[2];
                int tel = int.Parse(datos[3]);
                cadetes.Add(new Cadete(id, nom, dire, tel));//agrego a la lista de cadetes con el constructor
            }
            return cadetes;
        }

        public Cadeteria CargarCadeteria(string rutaArchivo)
        {
            string[] lineasCadeteria = File.ReadAllLines(rutaArchivo);//pongo la direccion del archivo
            string[] datosCadeteria = lineasCadeteria[0].Split(';');//separo la info
            string nombreCadeteria = datosCadeteria[0];
            int telefonoCadeteria;
            if (!int.TryParse(datosCadeteria[1], out telefonoCadeteria))
            {
                telefonoCadeteria = 0; //por si telefono no fuera un numero
            }
            var cadeteria = new Cadeteria(nombreCadeteria, telefonoCadeteria, new List<Cadete>(),null);//creo cadeteria usando el constructor y los datos, pongo null porque es requerido
            return cadeteria;
        }
    }

    public class AccesoADatosJason : IAccesoADatos
    {
        public List<Cadete> CargarCadetes(string rutaArchivo)
        {
            string json = File.ReadAllText(rutaArchivo);//leo todo el texto
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };//esto es para que el json ignore mayusculas o minisculas, sino coloco esto, por temas de la clase tendria que ir en mayuscula al inicio los json
            return JsonSerializer.Deserialize<List<Cadete>>(json, opciones);//coloco la linea de texto de tal manera quede como una lista de cadete en objeto json
        }
        public Cadeteria CargarCadeteria(string rutaArchivo)
        {
            string json = File.ReadAllText(rutaArchivo);
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };//esto es para que el json ignore mayusculas o minisculas
            return JsonSerializer.Deserialize<Cadeteria>(json, opciones);
        }

        public void GuardarCadeteria(string rutaArchivo, Cadeteria cadeteria)
        {
            var opcion = new JsonSerializerOptions { WriteIndented = true };//para que al serializar el json lo haga identado
            var json = JsonSerializer.Serialize(cadeteria, opcion);
            File.WriteAllText(rutaArchivo, json);
        }
    }
}
