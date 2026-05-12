using System;
using System.Data;
using SistemaEntregas.Entidades;

namespace SistemaEntregas.Datos.Interfaces
{
    public interface IHistorialRutaDAL
    {
        void GuardarHistorial(HIstorialRutas historial);
        DataTable ListarHistorial(int historialRu);
    }
}

