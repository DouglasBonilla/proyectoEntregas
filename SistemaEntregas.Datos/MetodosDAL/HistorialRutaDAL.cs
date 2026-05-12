using System.Data;
using Microsoft.Data.SqlClient;
using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;

namespace SistemaEntregas.Datos.MetodosDAL
{
    public class HistorialRutaDAL : IHistorialRutaDAL
    {
        public bool GuardarHistorial(HIstorialRutas entidad)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();

            // SQL con los nombres exactos de tu entidad/base de datos
            const string SQL = @"INSERT INTO HistorialRutas 
        (RutaId, RepartidorId, Departamento, FechaRuta, FechaCierre, TotalPaquetes, 
         TotalEntregados, TotalDevueltos, EstadoRuta, EnlaceGoogleMaps, Observaciones) 
        VALUES (@RutaId, @RepartidorId, @Departamento, @FechaRuta, @FechaCierre, @TotalPaquetes, 
                @TotalEntregados, @TotalDevueltos, @EstadoRuta, @EnlaceGoogleMaps, @Observaciones)";

            using SqlCommand cmd = new(SQL, cn);

            // Parámetros con nombres descriptivos para que coincidan con el SQL de arriba
            cmd.Parameters.Add("@RutaId", SqlDbType.Int).Value = entidad.RutaId;
            cmd.Parameters.Add("@RepartidorId", SqlDbType.Int).Value = entidad.RepartidorId;
            cmd.Parameters.Add("@Departamento", SqlDbType.VarChar).Value = entidad.Departamento;
            cmd.Parameters.Add("@FechaRuta", SqlDbType.DateTime).Value = entidad.FechaRuta;
            cmd.Parameters.Add("@FechaCierre", SqlDbType.DateTime).Value = DateTime.Now; // Se captura el momento exacto del guardado
            cmd.Parameters.Add("@TotalPaquetes", SqlDbType.Int).Value = entidad.TotalPaquetes;
            cmd.Parameters.Add("@TotalEntregados", SqlDbType.Int).Value = entidad.TotalEntregados;
            cmd.Parameters.Add("@TotalDevueltos", SqlDbType.Int).Value = entidad.TotalDevueltos;
            cmd.Parameters.Add("@EstadoRuta", SqlDbType.VarChar).Value = entidad.EstadoRuta;
            cmd.Parameters.Add("@EnlaceGoogleMaps", SqlDbType.VarChar).Value = entidad.EnlaceGoogleMaps;

            // Manejo de nulos para Observaciones
            cmd.Parameters.Add("@Observaciones", SqlDbType.VarChar).Value =
                string.IsNullOrEmpty(entidad.Observaciones) ? DBNull.Value : entidad.Observaciones;

            return cmd.ExecuteNonQuery() > 0;
        }

        public DataTable ListarHistorial()
        {
            DataTable dt = new();
            using SqlConnection cn = new(ConexionDb.Cadena);
            const string SQL = @"SELECT h.*, 
                                 (r.Nombre + ' ' + r.Apellido) as Repartidor
                                 FROM HistorialRutas h
                                 INNER JOIN Repartidores r ON h.RepartidorId = r.Id
                                 ORDER BY h.FechaCierre DESC";

            using SqlDataAdapter adp = new(SQL, cn);
            adp.Fill(dt);
            return dt;
        }

        public DataTable ObtenerPorRutaId(int rutaId)
        {
            DataTable dt = new();
            using SqlConnection cn = new(ConexionDb.Cadena);
            const string SQL = "SELECT * FROM HistorialRutas WHERE RutaId = @RutaId";

            using SqlDataAdapter adp = new(SQL, cn);
            adp.SelectCommand.Parameters.Add("@RutaId", SqlDbType.Int).Value = rutaId;
            adp.Fill(dt);
            return dt;
        }
    }
}