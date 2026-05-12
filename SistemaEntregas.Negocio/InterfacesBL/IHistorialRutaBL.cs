using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio.Validaciones;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Negocio.InterfacesBL
{
    public interface IHistorialRutaBL
    {
        void Guardar(HIstorialRutas historial);

        // Método para consultar todas las rutas finalizadas
        DataTable ListarTodo();

        // Opcional: Listar por rango de fechas para reportes
        DataTable ListarPorRangoFecha(DateTime inicio, DateTime fin);
    }
}
