using SistemaEntregas.Entidades;
using System.Data;

namespace SistemaEntregas.Datos.Interfaces
{
    public interface IDetalleRutaDAL
    {
        void Guardar(DetalleRuta detalle);
        DataTable ListarPorRuta(int rutaId);
    }
}
