using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Entities;
public class Usuario:EntidadBase
{
    public string Identificacion { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty; 
    public bool Activo { get; set; } = true;

    
}

