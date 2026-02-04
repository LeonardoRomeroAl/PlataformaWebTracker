using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

public class TransportistasModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public TransportistasModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public List<TransportistaDto>? Transportistas { get; set; }
    public List<UnidadOpcionDto> Unidades { get; set; } = new();
    public string? ErrorMessage { get; set; }

    [BindProperty]
    public TransportistaFormDto Nuevo { get; set; } = new();

    public async Task OnGetAsync(int? id)
    {
        await CargarTransportistasAsync();
        await CargarUnidadesAsync();

        if (id.HasValue)
        {
            await CargarTransportistaParaEdicionAsync(id.Value);
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CargarTransportistasAsync();
            await CargarUnidadesAsync();
            return Page();
        }

        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            HttpResponseMessage response;

            if (Nuevo.TransportistaId.HasValue && Nuevo.TransportistaId.Value > 0)
            {
                // Actualizar existente
                var dtoUpdate = new TransportistaCreateUpdateDto
                {
                    Nombre = Nuevo.Nombre,
                    Telefono = Nuevo.Telefono,
                    Edad = Nuevo.Edad,
                    Email = Nuevo.Email,
                    UsuarioId = Nuevo.UsuarioId,
                    UnidadId = Nuevo.UnidadId,
                    Activo = Nuevo.Activo
                };

                response = await client.PutAsJsonAsync($"/api/Seguimiento/transportistas/{Nuevo.TransportistaId.Value}", dtoUpdate);
            }
            else
            {
                // Crear nuevo
                var dtoCreate = new TransportistaCreateUpdateDto
                {
                    Nombre = Nuevo.Nombre,
                    Telefono = Nuevo.Telefono,
                    Edad = Nuevo.Edad,
                    Email = Nuevo.Email,
                    UsuarioId = Nuevo.UsuarioId,
                    UnidadId = Nuevo.UnidadId,
                    Activo = Nuevo.Activo
                };

                response = await client.PostAsJsonAsync("/api/Seguimiento/transportistas", dtoCreate);
            }

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Error al crear transportista: {response.StatusCode}";
                await CargarTransportistasAsync();
                return Page();
            }

            // limpiar formulario
            Nuevo = new TransportistaFormDto();

            // recargar lista
            await CargarTransportistasAsync();
            await CargarUnidadesAsync();
            return Page();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            await CargarTransportistasAsync();
            await CargarUnidadesAsync();
            return Page();
        }
    }

    private async Task CargarTransportistasAsync()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            var response = await client.GetAsync("/api/Seguimiento/transportistas");

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Error al consultar transportistas: {response.StatusCode}";
                Transportistas = new List<TransportistaDto>();
                return;
            }

            var data = await response.Content.ReadFromJsonAsync<List<TransportistaDto>>();
            Transportistas = data ?? new List<TransportistaDto>();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Transportistas = new List<TransportistaDto>();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            var response = await client.DeleteAsync($"/api/Seguimiento/transportistas/{id}");

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Error al eliminar transportista: {response.StatusCode}";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        await CargarTransportistasAsync();
        await CargarUnidadesAsync();
        return Page();
    }

    private async Task CargarTransportistaParaEdicionAsync(int id)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            var response = await client.GetAsync($"/api/Seguimiento/transportistas/{id}");

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Error al obtener transportista: {response.StatusCode}";
                return;
            }

            var item = await response.Content.ReadFromJsonAsync<TransportistaDto>();
            if (item is null) return;

            Nuevo = new TransportistaFormDto
            {
                TransportistaId = item.TransportistaId,
                Nombre = item.Nombre ?? string.Empty,
                Telefono = item.Telefono,
                Edad = item.Edad,
                Email = item.Email,
                UsuarioId = item.UsuarioId,
                UnidadId = item.UnidadId,
                Activo = item.Activo == "1" || item.Activo == "S"
            };
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }
    private async Task CargarUnidadesAsync()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            var response = await client.GetAsync("/api/Seguimiento/unidades");

            if (!response.IsSuccessStatusCode)
            {
                Unidades = new List<UnidadOpcionDto>();
                return;
            }

            var data = await response.Content.ReadFromJsonAsync<List<UnidadOpcionDto>>();
            Unidades = data ?? new List<UnidadOpcionDto>();
        }
        catch
        {
            Unidades = new List<UnidadOpcionDto>();
        }
    }
}

public class TransportistaDto
{
    public int TransportistaId { get; set; }
    public string? Nombre { get; set; }
    public string? Telefono { get; set; }
    public int? Edad { get; set; }
    public string? Email { get; set; }
    public int? UsuarioId { get; set; }
    public int? UnidadId { get; set; }
    public string? Activo { get; set; }  // 'S' / 'N'
}

public class TransportistaFormDto
{
    public int? TransportistaId { get; set; }
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Telefono { get; set; }

    public int? Edad { get; set; }

    [EmailAddress]
    [StringLength(200)]
    public string? Email { get; set; }

    public int? UsuarioId { get; set; } = null;

    public int? UnidadId { get; set; }

    public bool Activo { get; set; } = true;
}

public class TransportistaCreateUpdateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public int? Edad { get; set; }
    public string? Email { get; set; }
    public int? UsuarioId { get; set; } = null;
    public int? UnidadId { get; set; }
    public bool Activo { get; set; } = true;
}

public class UnidadOpcionDto
{
    public int UnidadId { get; set; }
    public string? Nombre { get; set; }
}
