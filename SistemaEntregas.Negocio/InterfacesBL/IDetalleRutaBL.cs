using SistemaEntregas.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace SistemaEntregas.Negocio.InterfacesBL
{
    public  interface IDetalleRutaBL
    {
        void Guardar(DetalleRuta detalle);
        DataTable ListarPorRuta(int rutaId);
        void EliminarPorRuta(int rutaId);
    }
}
