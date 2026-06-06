using Microsoft.AspNetCore.Identity;

namespace ProyectoIdentity.Identity;

public class MyUser : IdentityUser
{
    public int Carnet { get; set; }

    public DateTime FechaIngreso { get; set; }
}