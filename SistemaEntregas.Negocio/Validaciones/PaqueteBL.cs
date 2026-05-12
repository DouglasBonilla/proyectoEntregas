using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio.InterfacesBL;
using SIstemaEntregas.Negocio;
using System.Data;

namespace SistemaEntregas.Negocio.Validaciones
{
    public class PaqueteBL : IPaqueteBL
    {

        private readonly IPaqueteDAL _paqueteDAL;
        public PaqueteBL(IPaqueteDAL paqueteDAL)
        {
            _paqueteDAL = paqueteDAL;
        }

        public void Guardar(Paquete paquete)
        {
            ValidarPaquete(paquete);

            // Regla de negocio: El código de paquete debe ser único
            if (_paqueteDAL.ExisteCodigo(paquete.Codigo))
                throw new BussinesException($"El código de paquete '{paquete.Codigo}' ya existe en el sistema.");

            // Estado inicial por defecto si viene vacío
            if (string.IsNullOrWhiteSpace(paquete.Estado))
                paquete.Estado = "Pendiente";

            _paqueteDAL.Guardar(paquete);
        }

        public void Editar(Paquete paquete)
        {
            if (paquete.Id <= 0)
                throw new BussinesException("ID de paquete no válido.");

            ValidarPaquete(paquete);

            // Validar que el código no lo tenga OTRO paquete diferente al que estamos editando
            var paqueteExistente = _paqueteDAL.ObtenerPorId(paquete.Id);
            if (paqueteExistente != null && paqueteExistente.Codigo != paquete.Codigo)
            {
                if (_paqueteDAL.ExisteCodigo(paquete.Codigo))
                    throw new BussinesException("El nuevo código asignado ya pertenece a otro paquete.");
            }

            _paqueteDAL.Editar(paquete);
        }

        public void ActualizarEstado(int id, string nuevoEstado)
        {
            if (id <= 0)
                throw new BussinesException("ID de paquete no válido.");

            if (string.IsNullOrWhiteSpace(nuevoEstado))
                throw new BussinesException("El nuevo estado no puede estar vacío.");

            _paqueteDAL.ActualizarEstado(id, nuevoEstado);
        }

        public DataTable Listar() => _paqueteDAL.Listar();

        public DataTable ListarPendientesPorDepartamento(string departamento)
        {
            if (string.IsNullOrWhiteSpace(departamento))
                throw new BussinesException("Debe proporcionar un departamento para filtrar.");

            return _paqueteDAL.ListarPendientesPorDepartamento(departamento);
        }

        public Paquete? ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new BussinesException("ID no válido.");

            return _paqueteDAL.ObtenerPorId(id);
        }

        // --- Validaciones Privadas ---
        private void ValidarPaquete(Paquete paquete)
        {
            if (string.IsNullOrWhiteSpace(paquete.Codigo))
                throw new BussinesException("El código de seguimiento es obligatorio.");

            if (string.IsNullOrWhiteSpace(paquete.Descripcion))
                throw new BussinesException("La descripción del paquete es obligatoria.");

            if (paquete.ClienteId <= 0)
                throw new BussinesException("Debe asignar el paquete a un cliente válido.");

            if (string.IsNullOrWhiteSpace(paquete.Departamento))
                throw new BussinesException("El departamento de destino es obligatorio.");

            // Validación de Coordenadas (Básica)
            if (paquete.Latitud == 0 || paquete.Longitud == 0)
                throw new BussinesException("Las coordenadas (Latitud/Longitud) son necesarias para la ruta.");

            // Limpieza
            paquete.Codigo = paquete.Codigo.Trim().ToUpper();
            paquete.Descripcion = paquete.Descripcion.Trim();
            paquete.Departamento = paquete.Departamento.Trim();
        }

        public void Eliminar(int id)
        {
            _paqueteDAL.Eliminar(id);
        }
    }
}