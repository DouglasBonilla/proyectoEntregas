using SistemaEntregas.Entidades;
using System.Data;

namespace SistemaEntregas.Datos.Interfaces
{
    public interface IClienteDAL
    {
        void Guardar(Cliente cliente);
        void Editar(Cliente cliente);
        bool Eliminar(int id);
        DataTable Listar();
        Cliente? ObtenerPorId(int id);
        bool TienePaquetesRelacionados(int clienteId);
    }
}
