using System.Configuration;

namespace SistemaEntregas.Datos
{
    public static class ConexionDb
    {
        public static string Cadena =>
           ConfigurationManager.ConnectionStrings["SistemaEntregasDB"].ConnectionString
           ?? throw new InvalidOperationException("No se encontró la cadena de conexión SistemaEntregasDB");
    }
}
