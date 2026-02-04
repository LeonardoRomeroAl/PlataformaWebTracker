using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class LoginModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public LoginModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            Response.Redirect("/Unidades");
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            var response = await client.PostAsJsonAsync("/api/Auth/login", new { Username = Input.Username, Password = Input.Password });

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = "Usuario o contraseña incorrectos";
                return Page();
            }

            var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
            if (loginResponse == null || loginResponse.usuario == null || string.IsNullOrEmpty(loginResponse.token))
            {
                ErrorMessage = "Respuesta de autenticación inválida";
                return Page();
            }

            var rol = loginResponse.usuario.Rol ?? string.Empty;
            var rolLower = rol.ToLowerInvariant();
            if (rolLower != "worker" && rolLower != "admin")
            {
                ErrorMessage = "No tienes permisos para acceder a Seguimiento";
                return Page();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, loginResponse.usuario.Usuario ?? string.Empty),
                new Claim(ClaimTypes.Role, rol),
                new Claim("JwtToken", loginResponse.token)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToPage("/Unidades");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage("/Login");
    }
}

public class LoginInput
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string token { get; set; } = string.Empty;
    public LoginUsuarioDto? usuario { get; set; }
}

public class LoginUsuarioDto
{
    public int ApiUsuarioId { get; set; }
    public string? Usuario { get; set; }
    public string Rol { get; set; } = string.Empty;
}
