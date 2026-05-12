using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaEntregas.Entidades
{
    public class HIstorialRutas
    {
        public int Id { get; set; }
        public int RutaId { get; set; }
        public int RepartidorId { get; set; }
        public string Departamento { get; set; } = "";
        public DateTime FechaRuta { get; set; }
        public DateTime FechaCierre { get; set; }
        public int TotalPaquetes { get; set; }
        public int TotalEntregados { get; set; }
        public int TotalDevueltos { get; set; }
        public string EstadoRuta { get; set; } = "";
        public string EnlaceGoogleMaps { get; set; } = "";
        public string Observaciones { get; set; } = "";




    }
}
