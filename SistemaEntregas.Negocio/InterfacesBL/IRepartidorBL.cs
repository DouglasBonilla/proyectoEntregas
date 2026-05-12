using SistemaEntregas.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Negocio.InterfacesBL
{
    public interface IRepartidorBL
    {
        void Guardar(Repartidor repartidor);
        void Editar(Repartidor repartidor);
        void Eliminar(int id);
        DataTable Listar();
        DataTable ListarDisponibles();
        Repartidor? ObtenerPorId(int id);
    }
}
