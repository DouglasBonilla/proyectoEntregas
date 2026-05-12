using SistemaEntregas.Datos.Interfaces;
using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio.InterfacesBL;
using SIstemaEntregas.Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Negocio.Validaciones
{
    public class RolBL : IRolBL
    {
        private readonly IRolDAL _rolDAL;

        public RolBL(IRolDAL rolDAL)
        {
            _rolDAL = rolDAL;
        }

        public void Editar(Rol rol)
        {
            if (rol.Id <= 0)
                throw new BussinesException("El rol seleccionado no es valido");

            if (string.IsNullOrWhiteSpace(rol.NombreRol))
                throw new BussinesException("Rol es obligatorio");

            string nombre = rol.NombreRol.Trim();

            if (_rolDAL.ExistePorNombre(nombre, rol.Id))
                throw new BussinesException("Ya existe un rol con ese nombre");

            rol.NombreRol = nombre;

            _rolDAL.Editar(rol);
        }

 

        public void Guardar(Rol rol)
        {
            if (string.IsNullOrWhiteSpace(rol.NombreRol))
                throw new BussinesException("El rol es obligatorio");

            string nombre = rol.NombreRol.Trim();

            if (_rolDAL.ExistePorNombre(nombre))
                throw new BussinesException("Ya existe un rol con ese nombre");

            rol.NombreRol = nombre;

            _rolDAL.Guardar(rol);
        }

        public DataTable Listar() => _rolDAL.Listar();


        public Rol? ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new BussinesException("El rol seleccionado no es valido");

            return _rolDAL.ObtenerPorId(id);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new BussinesException("El rol seleccionado no es válido");

            // Ahora esto funcionará porque el DAL ya no es void
            bool exito = _rolDAL.Eliminar(id);

            if (!exito)
                throw new BussinesException("No se pudo eliminar el registro. Es posible que ya no exista.");
        }
    }
}
