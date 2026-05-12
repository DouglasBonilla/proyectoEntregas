using System.Data;
using Microsoft.Data.SqlClient;
using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;

namespace SistemaEntregas.Datos.MetodosDAL
{
    public class HistorialRutaDAL : IHistorialRutaDAL
    {
        public void GuardarHistorial(HIstorialRutas historial)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"INSERT INTO HistorialRutas 
                (RutaId, RepartidorId, Departamento, FechaRuta, FechaCierre, 
                 TotalPaquetes, TotalEntregados, TotalDevueltos, EstadoRuta, 
                 EnlaceGoogleMaps, Observaciones) 
                VALUES 
                (@RutaId, @RepId, @Depto, @FechaR, @FechaC, 
                 @TotalP, @TotalE, @TotalD, @Estado, 
                 @Maps, @Obs)";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.AddWithValue("@RutaId", historial.RutaId);
            cmd.Parameters.AddWithValue("@RepId", historial.RepartidorId);
            cmd.Parameters.AddWithValue("@Depto", historial.Departamento);
            cmd.Parameters.AddWithValue("@FechaR", historial.FechaRuta);
            cmd.Parameters.AddWithValue("@FechaC", historial.FechaCierre);
            cmd.Parameters.AddWithValue("@TotalP", historial.TotalPaquetes);
            cmd.Parameters.AddWithValue("@TotalE", historial.TotalEntregados);
            cmd.Parameters.AddWithValue("@TotalD", historial.TotalDevueltos);
            cmd.Parameters.AddWithValue("@Estado", historial.EstadoRuta);
            cmd.Parameters.AddWithValue("@Maps", historial.EnlaceGoogleMaps);
            cmd.Parameters.AddWithValue("@Obs", historial.Observaciones);

            cmd.ExecuteNonQuery();
        }

        public DataTable ListarHistorial()
        {
            DataTable dt = new DataTable();
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();

            // Unimos Nombre y Apellido con el alias 'NombreCompleto' 
            // para que coincida con lo que espera tu DataGridView
            const string SQL = @"SELECT 
                            h.Id, 
                            h.RutaId, 
                            h.FechaRuta, 
                            h.FechaCierre, 
                            (rep.Nombre + ' ' + rep.Apellido) AS NombreCompleto, 
                            h.TotalPaquetes, 
                            h.TotalEntregados, 
                            h.TotalDevueltos
                         FROM HistorialRutas h
                         INNER JOIN Repartidores rep ON h.RepartidorId = rep.Id
                         ORDER BY h.FechaCierre DESC";

            using SqlDataAdapter da = new SqlDataAdapter(SQL, cn);
            da.Fill(dt);
            return dt;
        }

        public DataTable ListarHistorial(int historialRu)
        {
            throw new NotImplementedException();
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