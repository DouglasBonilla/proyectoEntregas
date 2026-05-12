using SistemaEntregas.Entidades;
using System.Data;


namespace SistemaEntregas.Datos.Interfaces
{
    public interface IRolDAL
    {
        void Guardar(Rol rol);
        void Editar(Rol rol);
        bool Eliminar(int id);
        DataTable Listar();
        Rol? ObtenerPorId(int id);
        bool ExistePorNombre(string nombre, int? excluirId = null);

    }
}
