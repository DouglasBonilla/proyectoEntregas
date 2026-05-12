using SistemaEntregas.Entidades;
using System.Data;

namespace SistemaEntregas.Datos.Interfaces
{
    public interface IRepartidorDAL
    {
        void Guardar(Repartidor repartidor);
        void Editar(Repartidor repartidor);
        bool Eliminar(int id);
        DataTable Listar();
        DataTable ListarDisponibles(); 
        Repartidor? ObtenerPorId(int id);
    }
}
