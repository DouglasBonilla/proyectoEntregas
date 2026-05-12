using Microsoft.Data.SqlClient;
using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Datos.MetodosDAL
{
    public class RepartidorDAL : IRepartidorDAL
    {
        public void Editar(Repartidor repartidor)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"UPDATE Repartidores 
                                 SET Nombre = @Nombre, Apellido = @Apellido, Telefono = @Telefono, 
                                     Vehiculo = @Vehiculo, Matricula = @Matricula, Activo = @Activo 
                                 WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = repartidor.Nombre;
            cmd.Parameters.Add("@Apellido", SqlDbType.VarChar).Value = repartidor.Apellido;
            cmd.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = repartidor.Telefono;
            cmd.Parameters.Add("@Vehiculo", SqlDbType.VarChar).Value = repartidor.Vehiculo;
            cmd.Parameters.Add("@Matricula", SqlDbType.VarChar).Value = repartidor.Matricula;
            cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = repartidor.Activo;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = repartidor.Id;

            cmd.ExecuteNonQuery();
        }

        public bool Eliminar(int id)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "DELETE FROM Repartidores WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            // Guardamos el resultado: devuelve el número de filas afectadas
            int filasAfectadas = cmd.ExecuteNonQuery();

            // Retorna true si se eliminó al menos una fila
            return filasAfectadas > 0;
        }

        public void Guardar(Repartidor repartidor)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"INSERT INTO Repartidores (Nombre, Apellido, Telefono, Vehiculo, Matricula, Activo) 
                                 VALUES (@Nombre, @Apellido, @Telefono, @Vehiculo, @Matricula, @Activo)";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = repartidor.Nombre;
            cmd.Parameters.Add("@Apellido", SqlDbType.VarChar).Value = repartidor.Apellido;
            cmd.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = repartidor.Telefono;
            cmd.Parameters.Add("@Vehiculo", SqlDbType.VarChar).Value = repartidor.Vehiculo;
            cmd.Parameters.Add("@Matricula", SqlDbType.VarChar).Value = repartidor.Matricula;
            cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = repartidor.Activo;

            cmd.ExecuteNonQuery();
        }

        public DataTable Listar()
        {
            DataTable dt = new();
            using SqlConnection cn = new(ConexionDb.Cadena);
            const string SQL = "SELECT * FROM Repartidores";

            using SqlDataAdapter adp = new(SQL, cn);
            adp.Fill(dt);
            return dt;
        }

        public DataTable ListarDisponibles()
        {
            DataTable dt = new DataTable();
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();

            // Creamos 'NombreCompleto' uniendo Nombre y Apellido
            const string SQL = "SELECT Id, (Nombre + ' ' + Apellido) AS NombreCompleto FROM Repartidores WHERE Activo = 1";

            using SqlDataAdapter da = new SqlDataAdapter(SQL, cn);
            da.Fill(dt);
            return dt;
        }

        public Repartidor? ObtenerPorId(int id)
        {
            Repartidor? repartidor = null;
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "SELECT * FROM Repartidores WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            using SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                repartidor = new Repartidor
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Nombre = dr["Nombre"].ToString() ?? "",
                    Apellido = dr["Apellido"].ToString() ?? "",
                    Telefono = dr["Telefono"].ToString() ?? "",
                    Vehiculo = dr["Vehiculo"].ToString() ?? "",
                    Matricula = dr["Matricula"].ToString() ?? "",
                    Activo = Convert.ToBoolean(dr["Activo"])
                };
            }
            return repartidor;
        }
    }
}
