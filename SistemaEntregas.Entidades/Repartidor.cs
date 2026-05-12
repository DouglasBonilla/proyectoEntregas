using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaEntregas.Entidades
{
    public class Repartidor
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Vehiculo { get; set; } = "";
        public string Matricula { get; set; } = "";
        public bool Activo { get; set; } = true;
    }
}
