using System.Data;
using Microsoft.Data.SqlClient;
using SistemaEntregas.Entidades;
using SistemaEntregas.Datos.Interfaces;

namespace SistemaEntregas.Datos.MetodosDAL
{
    public class DetalleRutaDAL : IDetalleRutaDAL
    {
        public void Guardar(DetalleRuta detalle)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"INSERT INTO DetalleRuta (RutaId, PaqueteId, OrdenEntrega) 
                                 VALUES (@RutaId, @PaqueteId, @OrdenEntrega)";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@RutaId", SqlDbType.Int).Value = detalle.RutaId;
            cmd.Parameters.Add("@PaqueteId", SqlDbType.Int).Value = detalle.PaqueteId;
            cmd.Parameters.Add("@OrdenEntrega", SqlDbType.Int).Value = detalle.OrdenEntrega;

            cmd.ExecuteNonQuery();
        }

        public DataTable ListarPorRuta(int rutaId)
        {
            DataTable dt = new();
            using SqlConnection cn = new(ConexionDb.Cadena);
            const string SQL = @"SELECT d.Id, d.RutaId, d.PaqueteId, d.OrdenEntrega, 
                                        p.Codigo, p.Descripcion, p.Estado
                                 FROM DetalleRuta d
                                 INNER JOIN Paquetes p ON d.PaqueteId = p.Id
                                 WHERE d.RutaId = @RutaId
                                 ORDER BY d.OrdenEntrega ASC";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@RutaId", SqlDbType.Int).Value = rutaId;

            using SqlDataAdapter adp = new(cmd);
            adp.Fill(dt);
            return dt;
        }

        public void EliminarPorRuta(int rutaId)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "DELETE FROM DetalleRuta WHERE RutaId = @RutaId";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@RutaId", SqlDbType.Int).Value = rutaId;

            cmd.ExecuteNonQuery();
        }
    }
}