using Microsoft.Data.SqlClient;
using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Datos.MetodosDAL
{
    public class PaqueteDAL : IPaqueteDAL
    {
        public void ActualizarEstado(int id, string nuevoEstado)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "UPDATE Paquetes SET Estado = @Estado WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Estado", SqlDbType.VarChar).Value = nuevoEstado;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            cmd.ExecuteNonQuery();
        }

        public void Editar(Paquete paquete)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"UPDATE Paquetes 
                                 SET Codigo = @Codigo, Descripcion = @Descripcion, Estado = @Estado, 
                                     ClienteId = @ClienteId, Latitud = @Latitud, 
                                     Longitud = @Longitud, Departamento = @Departamento 
                                 WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = paquete.Codigo;
            cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = paquete.Descripcion;
            cmd.Parameters.Add("@Estado", SqlDbType.VarChar).Value = paquete.Estado;
            cmd.Parameters.Add("@ClienteId", SqlDbType.Int).Value = paquete.ClienteId;
            cmd.Parameters.Add("@Latitud", SqlDbType.Decimal).Value = paquete.Latitud;
            cmd.Parameters.Add("@Longitud", SqlDbType.Decimal).Value = paquete.Longitud;
            cmd.Parameters.Add("@Departamento", SqlDbType.VarChar).Value = paquete.Departamento;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = paquete.Id;

            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            using SqlCommand cmd = new("DELETE FROM Paquetes WHERE Id = @Id", cn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        public bool ExisteCodigo(string codigo)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "SELECT COUNT(*) FROM Paquetes WHERE Codigo = @Codigo";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = codigo;

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            return count > 0;
        }

        public void Guardar(Paquete paquete)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"INSERT INTO Paquetes (Codigo, Descripcion, Estado, ClienteId, Latitud, Longitud, Departamento) 
                                 VALUES (@Codigo, @Descripcion, @Estado, @ClienteId, @Latitud, @Longitud, @Departamento)";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = paquete.Codigo;
            cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = paquete.Descripcion;
            cmd.Parameters.Add("@Estado", SqlDbType.VarChar).Value = paquete.Estado;
            cmd.Parameters.Add("@ClienteId", SqlDbType.Int).Value = paquete.ClienteId;
            cmd.Parameters.Add("@Latitud", SqlDbType.Decimal).Value = paquete.Latitud;
            cmd.Parameters.Add("@Longitud", SqlDbType.Decimal).Value = paquete.Longitud;
            cmd.Parameters.Add("@Departamento", SqlDbType.VarChar).Value = paquete.Departamento;

            cmd.ExecuteNonQuery();
        }

        public DataTable Listar()
        {
            DataTable dt = new();
            using SqlConnection cn = new(ConexionDb.Cadena);
            // He añadido un JOIN para que en la lista se vea el nombre del cliente en lugar de solo el ID
            const string SQL = @"SELECT p.*, (c.Nombre + ' ' + c.Apellido) as Cliente 
                                 FROM Paquetes p 
                                 INNER JOIN Clientes c ON p.ClienteId = c.Id";

            using SqlDataAdapter adp = new(SQL, cn);
            adp.Fill(dt);
            return dt;
        }

        public DataTable ListarPendientesPorDepartamento(string departamento)
        {
            DataTable dt = new();
            using SqlConnection cn = new(ConexionDb.Cadena);
            const string SQL = @"SELECT * FROM Paquetes 
                                 WHERE Estado = 'Pendiente' AND Departamento = @Depto";

            using SqlDataAdapter adp = new(SQL, cn);
            adp.SelectCommand.Parameters.Add("@Depto", SqlDbType.VarChar).Value = departamento;
            adp.Fill(dt);
            return dt;
        }

        public Paquete? ObtenerPorId(int id)
        {
            Paquete? paquete = null;
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "SELECT * FROM Paquetes WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            using SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                paquete = new Paquete
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Codigo = dr["Codigo"].ToString() ?? "",
                    Descripcion = dr["Descripcion"].ToString() ?? "",
                    Estado = dr["Estado"].ToString() ?? "",
                    ClienteId = Convert.ToInt32(dr["ClienteId"]),
                    Latitud = Convert.ToDecimal(dr["Latitud"]),
                    Longitud = Convert.ToDecimal(dr["Longitud"]),
                    Departamento = dr["Departamento"].ToString() ?? ""
                };
            }
            return paquete;
        }
    }
}
