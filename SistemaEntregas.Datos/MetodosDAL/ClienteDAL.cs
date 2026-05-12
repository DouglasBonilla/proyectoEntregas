using Microsoft.Data.SqlClient;
using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Datos.MetodosDAL
{
    public class ClienteDAL : IClienteDAL
    {
        public void Editar(Cliente cliente)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"UPDATE Clientes 
                             SET Nombre = @Nombre, Apellido = @Apellido, Telefono = @Telefono, 
                                 Correo = @Correo, Direccion = @Direccion 
                             WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = cliente.Nombre;
            cmd.Parameters.Add("@Apellido", SqlDbType.VarChar).Value = cliente.Apellido;
            cmd.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = cliente.Telefono;
            cmd.Parameters.Add("@Correo", SqlDbType.VarChar).Value = cliente.Correo;
            cmd.Parameters.Add("@Direccion", SqlDbType.VarChar).Value = cliente.Direccion;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = cliente.Id;

            cmd.ExecuteNonQuery();
        }

        public bool Eliminar(int id)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();

            // Asegúrate de que el nombre de la tabla sea correcto (ej: Clientes)
            const string SQL = "DELETE FROM Clientes WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            // ExecuteNonQuery devuelve la cantidad de filas afectadas en SQL
            int filasAfectadas = cmd.ExecuteNonQuery();

            // Si filasAfectadas es 1 (o más), devuelve true (éxito)
            // Si es 0 (no encontró el ID), devuelve false
            return filasAfectadas > 0;
        }

        public void Guardar(Cliente cliente)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"INSERT INTO Clientes (Nombre, Apellido, Telefono, Correo, Direccion) 
                             VALUES (@Nombre, @Apellido, @Telefono, @Correo, @Direccion)";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = cliente.Nombre;
            cmd.Parameters.Add("@Apellido", SqlDbType.VarChar).Value = cliente.Apellido;
            cmd.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = cliente.Telefono;
            cmd.Parameters.Add("@Correo", SqlDbType.VarChar).Value = cliente.Correo;
            cmd.Parameters.Add("@Direccion", SqlDbType.VarChar).Value = cliente.Direccion;

            cmd.ExecuteNonQuery();
        }

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();

            // Creamos la columna 'NombreCompleto' uniendo Nombre y Apellido
            const string SQL = "SELECT Id, (Nombre + ' ' + Apellido) AS NombreCompleto FROM Clientes";

            using SqlDataAdapter da = new SqlDataAdapter(SQL, cn);
            da.Fill(dt);
            return dt;
        }

        public Cliente? ObtenerPorId(int id)
        {
            Cliente? cliente = null;
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "SELECT Id, Nombre, Apellido, Telefono, Correo, Direccion FROM Clientes WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            using SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                cliente = new Cliente
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Nombre = dr["Nombre"].ToString() ?? "",
                    Apellido = dr["Apellido"].ToString() ?? "",
                    Telefono = dr["Telefono"].ToString() ?? "",
                    Correo = dr["Correo"].ToString() ?? "",
                    Direccion = dr["Direccion"].ToString() ?? ""
                };
            }
            return cliente;
        }

        public bool TienePaquetesRelacionados(int clienteId)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            // Cambia 'Paquetes' por el nombre real de tu tabla si es distinto
            const string SQL = "SELECT COUNT(*) FROM Paquetes WHERE ClienteId = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = clienteId;

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            return count > 0;
        }
    }
}
