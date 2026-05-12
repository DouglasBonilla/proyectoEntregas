using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio.InterfacesBL;
using SIstemaEntregas.Negocio;
using System.Data;

namespace SistemaEntregas.Negocio.Validaciones
{
    public class DetalleRutaBL : IDetalleRutaBL
    {
        private readonly IDetalleRutaDAL _detalleRutaDAL;

        public DetalleRutaBL(IDetalleRutaDAL detalleRutaDAL)
        {
            _detalleRutaDAL = detalleRutaDAL;
        }

        public void EliminarPorRuta(int rutaId)
        {
            _detalleRutaDAL.EliminarPorRuta(rutaId);
        }

        public void Guardar(DetalleRuta detalle)
        {
            // 1. Validaciones básicas de IDs
            if (detalle.RutaId <= 0)
                throw new BussinesException("Debe especificar una ruta válida.");

            if (detalle.PaqueteId <= 0)
                throw new BussinesException("Debe seleccionar un paquete para añadir a la ruta.");

            if (detalle.OrdenEntrega <= 0)
                throw new BussinesException("El orden de entrega debe ser un número mayor a cero.");

            // 2. Validación de duplicados en la misma ruta
            // Consultamos los detalles actuales de esa ruta
            DataTable dtActual = _detalleRutaDAL.ListarPorRuta(detalle.RutaId);

            foreach (DataRow row in dtActual.Rows)
            {
                if (Convert.ToInt32(row["PaqueteId"]) == detalle.PaqueteId)
                {
                    throw new BussinesException("Este paquete ya ha sido agregado a la ruta actual.");
                }

                if (Convert.ToInt32(row["OrdenEntrega"]) == detalle.OrdenEntrega)
                {
                    throw new BussinesException($"Ya existe un paquete asignado a la posición de entrega #{detalle.OrdenEntrega}.");
                }
            }

            // 3. Si pasa las validaciones, procedemos a guardar
            _detalleRutaDAL.Guardar(detalle);
        }

        public DataTable ListarPorRuta(int rutaId)
        {
            if (rutaId <= 0)
                throw new BussinesException("ID de ruta no válido para realizar la consulta.");

            return _detalleRutaDAL.ListarPorRuta(rutaId);
        }
    }
}