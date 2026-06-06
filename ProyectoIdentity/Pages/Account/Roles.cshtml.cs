using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoIdentity.Identity;
using ProyectoIdentity.Pages.Account;

namespace ProyectoIdentity.Pages.Account;

[Authorize]
public class RolesModel : PageModel
{
    private readonly RoleManager<MyRol> _roleManager;
    private readonly UserManager<MyUser> _userManager;

    [BindProperty]
    public RolesDTO Rol { get; set; }
    public RolesModel(
        RoleManager<MyRol> roleManager,
        UserManager<MyUser> userManager
        )
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }
    public async Task<ActionResult> OnGet()
    {
        var MyRoles = await _roleManager.Roles.ToListAsync();
        ViewData["roles"] = MyRoles;
        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        var newRol = new MyRol();
        newRol.Name = Rol.Name;
        newRol.FechaCreacion = DateTime.Now;
        newRol.Descripcion = Rol.Descripcion;
        newRol.Activo = true;

        var res = await _roleManager.CreateAsync(newRol);

        //Asignar rol a usuario con la sesión activa
        var user = await _userManager.GetUserAsync(User);

        if (user != null)
        {
            var rolassign = await _userManager.AddToRoleAsync(user, Rol.Name);
        }

        return RedirectPermanent("/account/roles");
    }
}
