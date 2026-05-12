using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio.InterfacesBL;
using SIstemaEntregas.Negocio;
using System.Data;

namespace SistemaEntregas.Negocio.Validaciones
{
    public class RutaBL : IRutaBL
    {
        private readonly IRutaDAL _rutaDAL;

        public RutaBL(IRutaDAL rutaDAL)
        {
            _rutaDAL = rutaDAL;
        }

      

        public void Editar(Ruta ruta)
        {
            if (ruta.Id <= 0)
                throw new BussinesException("ID de ruta no válido.");

            ValidarRuta(ruta);

            _rutaDAL.Editar(ruta);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new BussinesException("Debe seleccionar una ruta válida.");

            // Aquí podrías validar si la ruta ya tiene paquetes asociados 
            // antes de permitir su eliminación.

            _rutaDAL.Eliminar(id);
        }

        public void FinalizarRuta(int id)
        {
            if (id <= 0)
                throw new BussinesException("ID de ruta no válido para finalizar.");

            // Lógica adicional: Podrías verificar si todos los paquetes 
            // del detalle ya están marcados como 'Entregados' o 'Devueltos'.

            _rutaDAL.FinalizarRuta(id);
        }

        public int Guardar(Ruta ruta)
        {
            ValidarRuta(ruta);

            // Regla: La fecha de una ruta nueva no puede ser del pasado
            if (ruta.FechaRuta.Date < DateTime.Today)
                throw new BussinesException("No se puede programar una ruta con una fecha anterior a hoy.");

            return _rutaDAL.Guardar(ruta);
        }

        public DataTable Listar() => _rutaDAL.Listar();

        public DataTable ObtenerResumenHoy() => _rutaDAL.ObtenerResumenHoy();

        // --- Validaciones Privadas ---
        private void ValidarRuta(Ruta ruta)
        {
            if (ruta.RepartidorId <= 0)
                throw new BussinesException("Debe asignar un repartidor a la ruta.");

            if (string.IsNullOrWhiteSpace(ruta.Departamento))
                throw new BussinesException("El departamento de destino es obligatorio.");

            if (string.IsNullOrWhiteSpace(ruta.EnlaceGoogleMaps))
                throw new BussinesException("El enlace de Google Maps es necesario para el seguimiento.");

            // Limpieza
            ruta.Departamento = ruta.Departamento.Trim();
            ruta.EnlaceGoogleMaps = ruta.EnlaceGoogleMaps.Trim();
        }
    }
}