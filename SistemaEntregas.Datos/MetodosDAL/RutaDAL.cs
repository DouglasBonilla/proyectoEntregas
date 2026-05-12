using System.Data;
using Microsoft.Data.SqlClient;
using SistemaEntregas.Entidades;
using SistemaEntregas.Datos.Interfaces;

namespace SistemaEntregas.Datos.MetodosDAL
{
    public class RutaDAL : IRutaDAL
    {
        public int Guardar(Ruta ruta)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();

            const string SQL = @"INSERT INTO Rutas (FechaRuta, Departamento, RepartidorId, EnlaceGoogleMaps) 
                         VALUES (@Fecha, @Depto, @RepId, @Maps);
                         SELECT SCOPE_IDENTITY();";

            using SqlCommand cmd = new(SQL, cn);

            
            cmd.Parameters.AddWithValue("@Fecha", ruta.FechaRuta);
            cmd.Parameters.AddWithValue("@Depto", ruta.Departamento);
            cmd.Parameters.AddWithValue("@RepId", ruta.RepartidorId);

            
            cmd.Parameters.AddWithValue("@Maps", (object)ruta.EnlaceGoogleMaps ?? DBNull.Value);

           
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Editar(Ruta ruta)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"UPDATE Rutas 
                                 SET FechaRuta = @Fecha, 
                                     Departamento = @Depto, 
                                     RepartidorId = @RepartidorId, 
                                     EnlaceGoogleMaps = @Enlace 
                                 WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Fecha", SqlDbType.DateTime).Value = ruta.FechaRuta;
            cmd.Parameters.Add("@Depto", SqlDbType.VarChar).Value = ruta.Departamento;
            cmd.Parameters.Add("@RepartidorId", SqlDbType.Int).Value = ruta.RepartidorId;
            cmd.Parameters.Add("@Enlace", SqlDbType.VarChar).Value = ruta.EnlaceGoogleMaps;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = ruta.Id;

            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "DELETE FROM Rutas WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            cmd.ExecuteNonQuery();
        }

        public void FinalizarRuta(int id)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "UPDATE Ruta SET Finalizada = 1 WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            cmd.ExecuteNonQuery();
        }

        public DataTable Listar()
        {
            DataTable dt = new();
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();

            // Unimos Nombre y Apellido con un espacio en medio 
            // y le ponemos el alias 'NombreCompleto' para que el resto del código funcione
            const string SQL = @"SELECT 
                            r.Id, 
                            r.FechaRuta, 
                            r.Departamento, 
                            (rep.Nombre + ' ' + rep.Apellido) AS NombreCompleto, 
                            r.EnlaceGoogleMaps,
                            r.RepartidorId
                         FROM Rutas r 
                         INNER JOIN Repartidores rep ON r.RepartidorId = rep.Id";

            using SqlDataAdapter da = new(SQL, cn);
            da.Fill(dt);
            return dt;
        }

        public DataTable ObtenerResumenHoy()
        {
            DataTable dt = new();
            using SqlConnection cn = new(ConexionDb.Cadena);
            const string SQL = @"SELECT r.*, (rep.Nombre + ' ' + rep.Apellido) as Repartidor 
                                 FROM Rutas r
                                 INNER JOIN Repartidores rep ON r.RepartidorId = rep.Id
                                 WHERE CAST(r.FechaRuta AS DATE) = CAST(GETDATE() AS DATE)";

            using SqlDataAdapter adp = new(SQL, cn);
            adp.Fill(dt);
            return dt;
        }
    }
}