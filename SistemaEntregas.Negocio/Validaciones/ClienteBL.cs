using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio.InterfacesBL;
using SIstemaEntregas.Negocio;
using System.Data;
using System.Text.RegularExpressions;

namespace SistemaEntregas.Negocio.Validaciones
{
    public class ClienteBL : IClienteBL
    {
        private readonly IClienteDAL _clienteDAL;

        public ClienteBL(IClienteDAL clienteDAL)
        {
            _clienteDAL = clienteDAL;
        }

        public void Guardar(Cliente cliente)
        {
            ValidarCliente(cliente);
            _clienteDAL.Guardar(cliente);
        }

        public void Editar(Cliente cliente)
        {
            if (cliente.Id <= 0)
                throw new BussinesException("ID de cliente no válido para edición.");

            ValidarCliente(cliente);
            _clienteDAL.Editar(cliente);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new BussinesException("El ID del cliente no es válido.");

          
            bool exito = _clienteDAL.Eliminar(id);

            if (!exito)
            {
                throw new BussinesException("No se pudo eliminar el cliente. Es posible que el registro ya no exista en la base de datos.");
            }
        }

        public DataTable Listar() => _clienteDAL.Listar();

        public Cliente? ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new BussinesException("ID no válido.");

            return _clienteDAL.ObtenerPorId(id);
        }

       
        private void ValidarCliente(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                throw new BussinesException("El nombre del cliente es obligatorio.");

            if (string.IsNullOrWhiteSpace(cliente.Apellido))
                throw new BussinesException("El apellido del cliente es obligatorio.");

            if (string.IsNullOrWhiteSpace(cliente.Telefono))
                throw new BussinesException("El teléfono es obligatorio.");

        
            if (!string.IsNullOrWhiteSpace(cliente.Correo))
            {
                if (!Regex.IsMatch(cliente.Correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    throw new BussinesException("El formato del correo electrónico no es válido.");
            }

          
            cliente.Nombre = cliente.Nombre.Trim();
            cliente.Apellido = cliente.Apellido.Trim();
            cliente.Telefono = cliente.Telefono.Trim();
            cliente.Correo = cliente.Correo?.Trim() ?? "";
            cliente.Direccion = cliente.Direccion?.Trim() ?? "";
        }
    }
}