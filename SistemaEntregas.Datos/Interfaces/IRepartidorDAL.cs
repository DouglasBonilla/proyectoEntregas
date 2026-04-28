using SistemaEntregas.Entidades;
using System.Data;

namespace SistemaEntregas.Datos.Interfaces
{
    public interface IRepartidorDAL
    {
        void Guardar(Repartidor repartidor);
        void Editar(Repartidor repartidor);
        DataTable Listar();
        DataTable ListarDisponibles(); 
        Repartidor? ObtenerPorId(int id);
    }
}
