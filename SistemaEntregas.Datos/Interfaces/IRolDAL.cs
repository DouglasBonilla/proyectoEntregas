using SistemaEntregas.Entidades;
using System.Data;


namespace SistemaEntregas.Datos.Interfaces
{
    public interface IRolDAL
    {
        DataTable Listar();
        Rol? ObtenerPorId(int id);
    }
}
