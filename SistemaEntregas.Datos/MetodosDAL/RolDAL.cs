using Microsoft.Data.SqlClient;
using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Datos.MetodosDAL
{
    public class RolDAL : IRolDAL
    {
        public void Guardar(Rol rol)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "INSERT INTO Roles(NombreRol) VALUES(@Nombre)";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = rol.NombreRol;
            cmd.ExecuteNonQuery();
        }

        public void Editar(Rol rol)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "UPDATE Roles SET NombreRol = @Nombre WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = rol.NombreRol;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = rol.Id;
            cmd.ExecuteNonQuery();
        }

        public bool Eliminar(int id) // Cambia void por bool
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "DELETE FROM Roles WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            // ExecuteNonQuery devuelve el número de filas afectadas
            int filasAfectadas = cmd.ExecuteNonQuery();

            // Si filasAfectadas es mayor a 0, significa que se borró algo
            return filasAfectadas > 0;
        }

        public DataTable Listar()
        {
            DataTable dt = new();
            using SqlConnection cn = new(ConexionDb.Cadena);
            const string SQL = "SELECT Id, NombreRol FROM Roles";

            using SqlDataAdapter adp = new(SQL, cn);
            adp.Fill(dt);
            return dt;
        }

        public Rol? ObtenerPorId(int id)
        {
            Rol? rol = null;
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "SELECT Id, NombreRol FROM Roles WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            using SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                rol = new Rol
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    NombreRol = dr["NombreRol"].ToString() ?? ""
                };
            }
            return rol;
        }

        public bool ExistePorNombre(string nombre, int? excluirId)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();

            // Esta lógica permite validar si un nombre existe, 
            // pero ignora el ID actual si estamos editando.
            string sql = "SELECT COUNT(*) FROM Roles WHERE NombreRol = @Nombre";
            if (excluirId.HasValue)
            {
                sql += " AND Id != @Id";
            }

            using SqlCommand cmd = new(sql, cn);
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = nombre;
            if (excluirId.HasValue)
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = excluirId.Value;
            }

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            return count > 0;
        }
    }
}
