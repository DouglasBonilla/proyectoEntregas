using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaEntregas.Entidades
{
    public class DetalleRuta
    {
        public int Id { get; set; }
        public int RutaId { get; set; }
        public int PaqueteId { get; set; }
        public int OrdenEntrega { get; set; }
    }
}
