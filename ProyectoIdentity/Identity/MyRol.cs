using Microsoft.AspNetCore.Identity;

namespace ProyectoIdentity.Identity
{
    public class MyRol : IdentityRole
    {
        public string Descripcion { get; set; }

        public DateTime FechaCreacion { get; set; }

        public bool Activo { get; set; }
    }
}