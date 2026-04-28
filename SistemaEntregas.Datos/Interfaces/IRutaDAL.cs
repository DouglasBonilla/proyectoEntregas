using SistemaEntregas.Entidades;
using System.Data;

namespace SistemaEntregas.Datos.Interfaces
{
    public interface IRutaDAL
    {
        int Guardar(Ruta ruta); // Retorna el ID generado para el detalle
        void FinalizarRuta(int id);
        DataTable Listar();
        DataTable ObtenerResumenHoy();
    }
}
