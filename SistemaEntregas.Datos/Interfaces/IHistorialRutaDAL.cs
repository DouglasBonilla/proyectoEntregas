using System;
using System.Data;
using SistemaEntregas.Entidades;

namespace SistemaEntregas.Datos.Interfaces
{
    public interface IHistorialRutaDAL
    {
        bool GuardarHistorial(HIstorialRutas historial);
        DataTable ListarHistorial();
    }
}

