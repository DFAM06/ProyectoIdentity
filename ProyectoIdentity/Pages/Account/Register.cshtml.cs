using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoIdentity.Identity;

namespace ProyectoIdentity.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly UserManager<MyUser> _userManager;

    [BindProperty]
    public RegisterDTO Register { get; set; }

    public string ReturnUrl { get; set; }

    public RegisterModel(UserManager<MyUser> userManager)
        => _userManager = userManager;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Register.Email))
        {
            ModelState.AddModelError(string.Empty, "Debe ingresar el correo.");
            return Page();
        }

        if (string.IsNullOrWhiteSpace(Register.Password))
        {
            ModelState.AddModelError(string.Empty, "Debe ingresar la contraseña.");
            return Page();
        }

        if (string.IsNullOrWhiteSpace(Register.Password2))
        {
            ModelState.AddModelError(string.Empty, "Debe verificar la contraseña.");
            return Page();
        }

        if (Register.Password != Register.Password2)
        {
            ModelState.AddModelError(string.Empty, "Las contraseñas no coinciden.");
            return Page();
        }

        var user = new MyUser
        {
            Carnet = Register.Carnet,
            FechaIngreso = DateTime.Now,
            Email = Register.Email,
            UserName = Register.Email
        };

        var res = await _userManager.CreateAsync(user, Register.Password);

        if (res.Succeeded)
        {
            return RedirectToPage("/Account/Login");
        }

        foreach (var error in res.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return Page();
    }
}
