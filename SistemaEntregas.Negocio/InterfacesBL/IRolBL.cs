using SistemaEntregas.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Negocio.InterfacesBL
{
    public  interface IRolBL
    {
        void Guardar(Rol rol);
        void Editar(Rol rol);
        void Eliminar(int id);
        DataTable Listar();
        Rol? ObtenerPorId(int id);
    }
}
