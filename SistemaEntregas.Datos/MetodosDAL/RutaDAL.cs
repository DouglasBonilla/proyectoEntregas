using System.Data;
using Microsoft.Data.SqlClient;
using SistemaEntregas.Entidades;
using SistemaEntregas.Datos.Interfaces;

namespace SistemaEntregas.Datos.MetodosDAL
{
    public class RutaDAL : IRutaDAL
    {
        public void Guardar(Ruta ruta)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"INSERT INTO Ruta (FechaRuta, Departamento, RepartidorId, EnlaceGoogleMaps) 
                                 VALUES (@Fecha, @Depto, @RepartidorId, @Enlace)";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Fecha", SqlDbType.DateTime).Value = ruta.FechaRuta;
            cmd.Parameters.Add("@Depto", SqlDbType.VarChar).Value = ruta.Departamento;
            cmd.Parameters.Add("@RepartidorId", SqlDbType.Int).Value = ruta.RepartidorId;
            cmd.Parameters.Add("@Enlace", SqlDbType.VarChar).Value = ruta.EnlaceGoogleMaps;

            cmd.ExecuteNonQuery();
        }

        public void Editar(Ruta ruta)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"UPDATE Ruta 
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
            const string SQL = "DELETE FROM Ruta WHERE Id = @Id";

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
            // He añadido un JOIN para que puedas ver el nombre del repartidor en la tabla
            const string SQL = @"SELECT r.*, (rep.Nombre + ' ' + rep.Apellido) as Repartidor 
                                 FROM Ruta r
                                 INNER JOIN Repartidores rep ON r.RepartidorId = rep.Id";

            using SqlDataAdapter adp = new(SQL, cn);
            adp.Fill(dt);
            return dt;
        }

        public DataTable ObtenerResumenHoy()
        {
            DataTable dt = new();
            using SqlConnection cn = new(ConexionDb.Cadena);
            const string SQL = @"SELECT r.*, (rep.Nombre + ' ' + rep.Apellido) as Repartidor 
                                 FROM Ruta r
                                 INNER JOIN Repartidores rep ON r.RepartidorId = rep.Id
                                 WHERE CAST(r.FechaRuta AS DATE) = CAST(GETDATE() AS DATE)";

            using SqlDataAdapter adp = new(SQL, cn);
            adp.Fill(dt);
            return dt;
        }
    }
}