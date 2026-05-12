using SistemaEntregas.Datos.MetodosDAL;
using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio.InterfacesBL;
using System;
using System.Data;

namespace SistemaEntregas.Negocio
{
    public class HistorialRutaBL : IHistorialRutaBL
    {
        private readonly HistorialRutaDAL _historialDAL;

        // Constructor que inyecta el DAL
        public HistorialRutaBL(HistorialRutaDAL historialDAL)
        {
            _historialDAL = historialDAL;
        }

        public void Guardar(HIstorialRutas historial)
        {
            if (historial.TotalPaquetes > 0)
            {
                _historialDAL.GuardarHistorial(historial);
            }
        }

        public DataTable ListarPorRangoFecha(DateTime inicio, DateTime fin)
        {
            return _historialDAL.ListarHistorial();
        }

        public DataTable ListarTodo()
        {
            return _historialDAL.ListarHistorial();
        }
    }
}