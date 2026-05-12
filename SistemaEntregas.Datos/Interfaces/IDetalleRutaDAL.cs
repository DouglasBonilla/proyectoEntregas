using SistemaEntregas.Entidades;
using System.Data;
using System.Security.Cryptography;

namespace SistemaEntregas.Datos.Interfaces
{
    public interface IDetalleRutaDAL
    {
        void Guardar(DetalleRuta detalle);
        DataTable ListarPorRuta(int rutaId);
        void EliminarPorRuta(int rutaId);
    }
}
