using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio.InterfacesBL;
using SIstemaEntregas.Negocio;
using System.Data;

namespace SistemaEntregas.Negocio.Validaciones
{
    public class RepartidorBL : IRepartidorBL
    {
        private readonly IRepartidorDAL _repartidorDAL;

        public RepartidorBL(IRepartidorDAL repartidorDAL)
        {
            _repartidorDAL = repartidorDAL;
        }

        public void Guardar(Repartidor repartidor)
        {
            ValidarRepartidor(repartidor);

            // Por defecto, un repartidor nuevo entra como Activo
            repartidor.Activo = true;

            _repartidorDAL.Guardar(repartidor);
        }

        public void Editar(Repartidor repartidor)
        {
            if (repartidor.Id <= 0)
                throw new BussinesException("ID de repartidor no válido.");

            ValidarRepartidor(repartidor);

            _repartidorDAL.Editar(repartidor);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new BussinesException("ID de repartidor no válido.");

            // Capturamos el resultado del DAL
            bool exito = _repartidorDAL.Eliminar(id);

            if (!exito)
            {
                throw new BussinesException("No se pudo eliminar el repartidor. Es posible que ya no exista en el sistema.");
            }
        }

        public DataTable Listar() => _repartidorDAL.Listar();

        public DataTable ListarDisponibles() => _repartidorDAL.ListarDisponibles();

        public Repartidor? ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new BussinesException("ID no válido.");

            return _repartidorDAL.ObtenerPorId(id);
        }

        // --- Validaciones Privadas ---
        private void ValidarRepartidor(Repartidor repartidor)
        {
            if (string.IsNullOrWhiteSpace(repartidor.Nombre))
                throw new BussinesException("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(repartidor.Apellido))
                throw new BussinesException("El apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(repartidor.Telefono))
                throw new BussinesException("El teléfono de contacto es obligatorio.");

            if (string.IsNullOrWhiteSpace(repartidor.Vehiculo))
                throw new BussinesException("Debe especificar el tipo de vehículo.");

            if (string.IsNullOrWhiteSpace(repartidor.Matricula))
                throw new BussinesException("La matrícula/placa del vehículo es obligatoria.");

            // Limpieza y normalización
            repartidor.Nombre = repartidor.Nombre.Trim();
            repartidor.Apellido = repartidor.Apellido.Trim();
            repartidor.Telefono = repartidor.Telefono.Trim();
            repartidor.Vehiculo = repartidor.Vehiculo.Trim();
            repartidor.Matricula = repartidor.Matricula.Trim().ToUpper(); // Matrículas siempre en mayúsculas
        }
    }
}