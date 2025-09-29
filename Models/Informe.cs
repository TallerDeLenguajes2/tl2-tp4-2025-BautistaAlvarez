using Microsoft.Net.Http.Headers;

namespace tl2_tp4_2025_BautistaAlvarez.Models
{
    public class Informe//manera de hacer get y private set, se necesita si o si del constructor para funcionar bien con api
    {
        public int TotalEnvios { get; private set; }
        public float MontoTotal { get; private set; }
        public float PromedioEnvios { get; private set; }
        public List<InformeCadete> ListadoDeInformeCadete { get; private set; }

        public Informe(int tEnvios, float mTotal, float promedioEnv, List<InformeCadete> lista)
        {
            TotalEnvios = tEnvios;
            MontoTotal = mTotal;
            PromedioEnvios = promedioEnv;
            ListadoDeInformeCadete = lista;
        }
/*
        public void AgregarInformeCadete(InformeCadete info)
        {
            ListadoDeInformeCadete.Add(info);
        }
        public void EstablecerListadoInforme(List<InformeCadete> lista) {
            ListadoDeInformeCadete = lista;
        }
*/
    }

    public class InformeCadete
    {
        public string NombreCadete { get; private set; }
        public int CantidadEnvios { get; private set; }
        public float MontoACobrar { get; private set; }

        public InformeCadete(string nomCadet, int cantEnv, float monto)
        {
            NombreCadete = nomCadet;
            CantidadEnvios = cantEnv;
            MontoACobrar = monto;
        }

        }
}