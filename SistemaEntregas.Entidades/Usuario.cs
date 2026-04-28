using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaEntregas.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = "";
        public string Clave { get; set; } = "";
        public string NombreCompleto { get; set; } = "";
        public int RolId { get; set; }
        
        public string NombreRol { get; set; } = "";
    }
}
