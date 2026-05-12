using Microsoft.Data.SqlClient;
using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace SistemaEntregas.Datos.MetodosDAL
{
    public class UsuarioDAL : IUsuarioDAL
    {
        //hash para guardar clave
        public static string GenerarHash(string texto)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(texto));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
        public void Editar(Usuario usuario)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = @"UPDATE Usuarios 
                         SET NombreUsuario = @User, 
                             Clave = @Pass, 
                             NombreCompleto = @Nombre, 
                             RolId = @RolId 
                         WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@User", SqlDbType.VarChar).Value = usuario.NombreUsuario;
            cmd.Parameters.Add("@Pass", SqlDbType.VarChar).Value = GenerarHash(usuario.Clave);
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = usuario.NombreCompleto;
            cmd.Parameters.Add("@RolId", SqlDbType.Int).Value = usuario.RolId;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = usuario.Id;

            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "DELETE FROM Usuarios WHERE Id = @Id";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            cmd.ExecuteNonQuery();
        }

        public bool ExisteNombreUsuario(string nombreUsuario, int? excluirId = null)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            string sql = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @User ";
            if (excluirId.HasValue) sql += "AND Id <> @Id";

            using SqlCommand cmd = new(sql, cn);
            cmd.Parameters.Add("@User", SqlDbType.VarChar).Value = nombreUsuario;
            if (excluirId.HasValue) cmd.Parameters.Add("@Id", SqlDbType.Int).Value = excluirId;

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public void Guardar(Usuario usuario)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();
            const string SQL = "INSERT INTO Usuarios(NombreUsuario, Clave, NombreCompleto, RolId) VALUES(@User, @Pass, @Nombre, @RolId)";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@User", SqlDbType.VarChar).Value = usuario.NombreUsuario;

            cmd.Parameters.Add("@Pass", SqlDbType.VarChar).Value = GenerarHash(usuario.Clave);

            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = usuario.NombreCompleto;
            cmd.Parameters.Add("@RolId", SqlDbType.Int).Value = usuario.RolId;
            cmd.ExecuteNonQuery();
        }

        public DataTable Listar()
        {
            DataTable tabla = new();
            using SqlConnection cn = new(ConexionDb.Cadena);
            const string SQL = "SELECT u.Id, u.NombreUsuario, u.NombreCompleto, r.NombreRol FROM Usuarios u INNER JOIN Roles r ON u.RolId = r.Id";
            using SqlDataAdapter da = new(SQL, cn);
            da.Fill(tabla);
            return tabla;
        }

        public Usuario? Login(string nombreUsuario, string clave)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();

            const string SQL = @"SELECT u.Id, u.NombreUsuario, u.NombreCompleto, u.RolId, r.NombreRol 
                         FROM Usuarios u 
                         INNER JOIN Roles r ON u.RolId = r.Id 
                         WHERE u.NombreUsuario = @User AND u.Clave = @Pass";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@User", SqlDbType.VarChar).Value = nombreUsuario;

            cmd.Parameters.Add("@Pass", SqlDbType.VarChar).Value = GenerarHash(clave);

            using SqlDataReader dr = cmd.ExecuteReader();
            if (!dr.Read()) return null;

            return new Usuario
            {
                Id = Convert.ToInt32(dr["Id"]),
                NombreUsuario = dr["NombreUsuario"].ToString() ?? "",
                NombreCompleto = dr["NombreCompleto"].ToString() ?? "",
                RolId = Convert.ToInt32(dr["RolId"]),
                NombreRol = dr["NombreRol"].ToString() ?? ""
            };
        }
    }
}
