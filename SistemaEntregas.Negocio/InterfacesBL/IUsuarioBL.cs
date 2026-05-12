using SistemaEntregas.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Negocio.InterfacesBL
{
    public interface IUsuarioBL 
    {
        void Guardar(Usuario usuario);
        void Editar(Usuario usuario, bool actualizarPassword);
        void Eliminar(int id);
        DataTable Listar();
        Usuario ObtenerPorId(int id);
        Usuario? Login(string nombreUsuario, string clave);
        bool ExisteNombreUsuario(string nombreUsuario, int? excluirId = null);
    }
}
