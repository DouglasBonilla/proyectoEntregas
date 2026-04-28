using SistemaEntregas.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Datos.Interfaces
{
    public interface IUsuarioDAL
    {
        void Guardar(Usuario usuario);
        void Editar(Usuario usuario);
        void Eliminar(int id);
        DataTable Listar();
        Usuario? Login(string nombreUsuario, string clave); 
        bool ExisteNombreUsuario(string nombreUsuario, int? excluirId = null);
    }
}
