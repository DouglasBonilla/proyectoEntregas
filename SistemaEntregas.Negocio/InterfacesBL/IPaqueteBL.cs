using SistemaEntregas.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaEntregas.Negocio.InterfacesBL
{
    public interface IPaqueteBL
    {
       
        void Guardar(Paquete paquete);
        void Editar(Paquete paquete);
        void ActualizarEstado(int id, string nuevoEstado); //para entregas
        void Eliminar(int id);
        DataTable Listar();
        DataTable ListarPendientesPorDepartamento(string departamento);
        Paquete? ObtenerPorId(int id);
    }
}
