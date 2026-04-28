using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaEntregas.Entidades
{
    public class Ruta
    {
        public int Id { get; set; }
        public DateTime FechaRuta { get; set; } = DateTime.Now;
        public string Departamento { get; set; } = "";
        public int RepartidorId { get; set; }
        public string EnlaceGoogleMaps { get; set; } = "";
    }
}
