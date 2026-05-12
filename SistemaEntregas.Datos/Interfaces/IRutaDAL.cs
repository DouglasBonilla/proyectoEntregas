using SistemaEntregas.Entidades;
using System.Data;

namespace SistemaEntregas.Datos.Interfaces
{
    public interface IRutaDAL
    {
        void Guardar(Ruta ruta);
        void Editar(Ruta ruta);
        void Eliminar(int id);
        void FinalizarRuta(int id);
        DataTable Listar();
        DataTable ObtenerResumenHoy();
    }
}
