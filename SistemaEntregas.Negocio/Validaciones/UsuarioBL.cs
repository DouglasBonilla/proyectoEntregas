using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio.InterfacesBL;
using SIstemaEntregas.Negocio;
using System.Data;

namespace SistemaEntregas.Negocio.Validaciones
{
    public class UsuarioBL : IUsuarioBL
    {
        private readonly IUsuarioDAL _usuarioDAL;

        public UsuarioBL(IUsuarioDAL usuarioDAL)
        {
            _usuarioDAL = usuarioDAL;
        }

        public void Guardar(Usuario usuario)
        {
            ValidarUsuario(usuario, esEdicion: false);

            if (_usuarioDAL.ExisteNombreUsuario(usuario.NombreUsuario))
                throw new BussinesException("El nombre de usuario ya está en uso.");

            _usuarioDAL.Guardar(usuario);
        }

        public Usuario ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new BussinesException("El ID de usuario no es válido.");

            return _usuarioDAL.ObtenerPorId(id);
        }
        public void Editar(Usuario usuario, bool actualizarPassword)
        {
            // 1. Validaciones básicas
            if (usuario.Id <= 0) throw new BussinesException("ID no válido");

            // 2. Tu validación de nombre duplicado (la que ya tenías)
            if (_usuarioDAL.ExisteNombreUsuario(usuario.NombreUsuario, usuario.Id))
                throw new BussinesException("El nombre de usuario ya está asignado a otra cuenta.");

            // 3. LLAMADA CORREGIDA (Aquí es donde se quita el error rojo)
            _usuarioDAL.Editar(usuario, actualizarPassword);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new BussinesException("ID de usuario no válido.");

            bool exito = _usuarioDAL.Eliminar(id);

            if (!exito)
            {
                throw new BussinesException("No se pudo eliminar el usuario. Es posible que ya haya sido eliminado por otro administrador.");
            }
        }

        public DataTable Listar() => _usuarioDAL.Listar();

        public Usuario? Login(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(clave))
                throw new BussinesException("Usuario y contraseña son requeridos.");

            // El DAL se encargará de comparar el hash de la clave enviada
            return _usuarioDAL.Login(nombreUsuario, clave);
        }

        public bool ExisteNombreUsuario(string nombreUsuario, int? excluirId = null)
        {
            return _usuarioDAL.ExisteNombreUsuario(nombreUsuario, excluirId);
        }

        // --- Validaciones Privadas ---
        private void ValidarUsuario(Usuario usuario, bool esEdicion)
        {
            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                throw new BussinesException("El nombre de usuario es obligatorio.");

            // La clave es obligatoria al crear, pero podría ser opcional al editar 
            // si decides que el usuario no siempre quiera cambiarla.
            if (!esEdicion && string.IsNullOrWhiteSpace(usuario.Clave))
                throw new BussinesException("La contraseña es obligatoria para nuevos usuarios.");

            if (string.IsNullOrWhiteSpace(usuario.NombreCompleto))
                throw new BussinesException("El nombre completo es obligatorio.");

            if (usuario.RolId <= 0)
                throw new BussinesException("Debe asignar un rol al usuario.");

            // Normalización
            usuario.NombreUsuario = usuario.NombreUsuario.Trim();
            usuario.NombreCompleto = usuario.NombreCompleto.Trim();
        }
    }
}