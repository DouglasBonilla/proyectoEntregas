using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaEntregas.Entidades
{
    public class Paquete
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string Estado { get; set; } = "Pendiente";
        public int ClienteId { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public string Departamento { get; set; } = "";
    }
}
