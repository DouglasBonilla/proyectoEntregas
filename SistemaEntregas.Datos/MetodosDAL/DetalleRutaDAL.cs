using System.Data;
using Microsoft.Data.SqlClient;
using SistemaEntregas.Entidades;
using SistemaEntregas.Datos.Interfaces;

namespace SistemaEntregas.Datos.MetodosDAL
{
    public class DetalleRutaDAL : IDetalleRutaDAL
    {
        // Asegúrate de que el parámetro se llame "detalle" (en minúscula)
        public void Guardar(DetalleRuta detalle)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"INSERT INTO DetalleRutas (RutaId, PaqueteId, OrdenEntrega) 
                         VALUES (@RutaId, @PaqueteId, @Orden)";

            using SqlCommand cmd = new(SQL, cn);

            // USAMOS "detalle" para sacar los datos
            cmd.Parameters.AddWithValue("@RutaId", detalle.RutaId);
            cmd.Parameters.AddWithValue("@PaqueteId", detalle.PaqueteId);
            cmd.Parameters.AddWithValue("@Orden", detalle.OrdenEntrega);

            cmd.ExecuteNonQuery();
        }

        public DataTable ListarPorRuta(int rutaId)
        {
            DataTable dt = new DataTable();
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();

            // Importante: Seleccionar p.Estado haciendo JOIN con la tabla Paquetes
            const string SQL = @"SELECT d.PaqueteId, p.Codigo, p.Estado 
                         FROM DetalleRutas d
                         INNER JOIN Paquetes p ON d.PaqueteId = p.Id
                         WHERE d.RutaId = @RutaId";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.AddWithValue("@RutaId", rutaId);

            using SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        public void EliminarPorRuta(int rutaId)
        {
            using (SqlConnection cn = new SqlConnection(ConexionDb.Cadena))
            {
                cn.Open();
                // Usamos el nombre exacto que sale en el error de la imagen 26
                string sql = "DELETE FROM DetalleRutas WHERE RutaId = @RutaId";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@RutaId", rutaId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

}