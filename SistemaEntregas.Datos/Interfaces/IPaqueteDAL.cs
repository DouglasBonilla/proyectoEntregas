using SistemaEntregas.Entidades;
using System.Data;

namespace SistemaEntregas.Datos.Interfaces
{
    public interface IPaqueteDAL
    {
        void Guardar(Paquete paquete);
        void Editar(Paquete paquete);
        void ActualizarEstado(int id, string nuevoEstado); //para entregas
        void Eliminar(int id);
        DataTable Listar();
        DataTable ListarPendientesPorDepartamento(string departamento); 
        Paquete? ObtenerPorId(int id);
        bool ExisteCodigo(string codigo);
    }
}
