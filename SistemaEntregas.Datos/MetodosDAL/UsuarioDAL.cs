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
        public bool Editar(Usuario usuario, bool actualizarPassword)
        {
            using SqlConnection cn = new(ConexionDb.Cadena);
            cn.Open();

            // 1. Definimos el SQL dependiendo de si queremos cambiar la clave o no
            string sql;
            if (actualizarPassword)
            {
                sql = @"UPDATE Usuarios 
                SET NombreUsuario = @User, 
                    Clave = @Pass, 
                    NombreCompleto = @Nombre, 
                    RolId = @RolId 
                WHERE Id = @Id";
            }
            else
            {
                sql = @"UPDATE Usuarios 
                SET NombreUsuario = @User, 
                    NombreCompleto = @Nombre, 
                    RolId = @RolId 
                WHERE Id = @Id";
            }

            using SqlCommand cmd = new(sql, cn);

            // 2. Parámetros comunes
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = usuario.Id;
            cmd.Parameters.Add("@User", SqlDbType.VarChar).Value = usuario.NombreUsuario;
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = usuario.NombreCompleto;
            cmd.Parameters.Add("@RolId", SqlDbType.Int).Value = usuario.RolId;

            // 3. Parámetro condicional (Solo si hay nueva clave)
            if (actualizarPassword)
            {
                cmd.Parameters.Add("@Pass", SqlDbType.VarChar).Value = GenerarHash(usuario.Clave);
            }

            // 4. Ejecutamos y retornamos true si se afectó una fila
            int filas = cmd.ExecuteNonQuery();
            return filas > 0;
        }

        public bool Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(ConexionDb.Cadena))
            {
                cn.Open();
                const string sql = "DELETE FROM Usuarios WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
            }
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

        public Usuario ObtenerPorId(int id)
        {
            Usuario usuario = null;

            // Usamos 'using' para asegurar que la conexión se cierre sola al terminar
            using (SqlConnection cn = new SqlConnection(ConexionDb.Cadena))
            {
                cn.Open();

                // Consulta con INNER JOIN para traer el NombreRol de la tabla Roles
                string sql = @"SELECT u.Id, u.NombreUsuario, u.Clave, u.NombreCompleto, u.RolId, r.NombreRol 
                       FROM Usuarios u 
                       INNER JOIN Roles r ON u.RolId = r.Id 
                       WHERE u.Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    // Evitamos inyección SQL usando parámetros
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            // Mapeamos los datos de la fila al objeto Usuario
                            usuario = new Usuario
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                NombreUsuario = dr["NombreUsuario"].ToString(),
                                Clave = dr["Clave"].ToString(),
                                NombreCompleto = dr["NombreCompleto"].ToString(),
                                RolId = Convert.ToInt32(dr["RolId"]),
                                NombreRol = dr["NombreRol"].ToString()
                            };
                        }
                    }
                }
            }
            return usuario;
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

            // Esta consulta ya sabemos que funciona porque el test de depuración pasó
            const string SQL = @"SELECT u.Id, u.NombreUsuario, u.NombreCompleto, u.RolId, r.NombreRol 
                         FROM Usuarios u 
                         INNER JOIN Roles r ON u.RolId = r.Id 
                         WHERE u.NombreUsuario = @User AND u.Clave = @Pass";

            using SqlCommand cmd = new(SQL, cn);
            cmd.Parameters.Add("@User", SqlDbType.VarChar).Value = nombreUsuario;
            cmd.Parameters.Add("@Pass", SqlDbType.VarChar).Value = GenerarHash(clave);

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                // Si entra aquí, devolvemos el usuario encontrado
                return new Usuario
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    NombreUsuario = dr["NombreUsuario"].ToString() ?? "",
                    NombreCompleto = dr["NombreCompleto"].ToString() ?? "",
                    RolId = Convert.ToInt32(dr["RolId"]),
                    NombreRol = dr["NombreRol"].ToString() ?? ""
                };
            }

            return null; // Solo si realmente no coincide nada
        }

        public void Editar(Usuario usuario)
        {
            throw new NotImplementedException();
        }
    }
}
