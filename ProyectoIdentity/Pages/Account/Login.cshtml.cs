using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoIdentity.Identity;

namespace ProyectoIdentity.Pages.Account;

[AllowAnonymous]
public class LoginModel : PageModel
{
    private readonly SignInManager<MyUser> _signInManager;

    public LoginModel(SignInManager<MyUser> signInManager)
    {
        _signInManager = signInManager;
    }

    [BindProperty]
    public LoginDTO Login { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Login.Email))
        {
            ModelState.AddModelError(string.Empty, "Debe ingresar el correo.");
            return Page();
        }

        if (string.IsNullOrWhiteSpace(Login.Password))
        {
            ModelState.AddModelError(string.Empty, "Debe ingresar la contraseña.");
            return Page();
        }

        var res = await _signInManager
            .PasswordSignInAsync(Login.Email, Login.Password, true, true);

        if (res.Succeeded)
        {
            return LocalRedirect("/");
        }

        if (res.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "La cuenta está bloqueada temporalmente por demasiados intentos fallidos.");
            return Page();
        }

        ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");
        return Page();
    }
}
