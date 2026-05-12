using SistemaEntregas.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Negocio.InterfacesBL
{
    public  interface IRutaBL
    {
        int Guardar(Ruta ruta);
        void Editar(Ruta ruta);
        void Eliminar(int id);
        void FinalizarRuta(int id);
        DataTable Listar();
        DataTable ObtenerResumenHoy();
    }
}
