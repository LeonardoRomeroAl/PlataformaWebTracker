using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class UnidadesModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public UnidadesModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public List<UnidadDto>? Unidades { get; set; }
    public string? ErrorMessage { get; set; }

    [BindProperty]
    public UnidadFormDto Nueva { get; set; } = new();

    public async Task OnGetAsync(int? id)
    {
        await CargarUnidadesAsync();

        if (id.HasValue)
        {
            await CargarUnidadParaEdicionAsync(id.Value);
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CargarUnidadesAsync();
            return Page();
        }

        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            HttpResponseMessage response;

            var dto = new UnidadCreateUpdateDto
            {
                Nombre = Nueva.Nombre,
                Placas = Nueva.Placas,
                Descripcion = Nueva.Descripcion,
                Activo = Nueva.Activo
            };

            if (Nueva.UnidadId.HasValue && Nueva.UnidadId.Value > 0)
            {
                response = await client.PutAsJsonAsync($"/api/Seguimiento/unidades/{Nueva.UnidadId.Value}", dto);
            }
            else
            {
                response = await client.PostAsJsonAsync("/api/Seguimiento/unidades", dto);
            }

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Error al guardar unidad: {response.StatusCode}";
                await CargarUnidadesAsync();
                return Page();
            }

            // Evitar reusar el id en la URL o en el formulario después de guardar
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            await CargarUnidadesAsync();
            return Page();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            var response = await client.DeleteAsync($"/api/Seguimiento/unidades/{id}");

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Error al eliminar unidad: {response.StatusCode}";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        // Redirigir para limpiar querystring (?id=...) y el formulario
        return RedirectToPage();
    }

    private async Task CargarUnidadesAsync()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            var response = await client.GetAsync("/api/Seguimiento/unidades");

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Error al consultar la API: {response.StatusCode}";
                Unidades = new List<UnidadDto>();
                return;
            }

            var data = await response.Content.ReadFromJsonAsync<List<UnidadDto>>();
            Unidades = data ?? new List<UnidadDto>();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Unidades = new List<UnidadDto>();
        }
    }

    private async Task CargarUnidadParaEdicionAsync(int id)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            var response = await client.GetAsync($"/api/Seguimiento/unidades/{id}");

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Error al obtener unidad: {response.StatusCode}";
                return;
            }

            var item = await response.Content.ReadFromJsonAsync<UnidadDto>();
            if (item is null) return;

            Nueva = new UnidadFormDto
            {
                UnidadId = item.UnidadId,
                Nombre = item.Nombre ?? string.Empty,
                Placas = item.Placas,
                Descripcion = item.Descripcion,
                Activo = item.Activo == "1" || item.Activo == "S"
            };
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }
}

public class UnidadDto
{
    public int UnidadId { get; set; }
    public string? Nombre { get; set; }
    public string? Placas { get; set; }
    public string? Descripcion { get; set; }
    public string? Activo { get; set; }
}

public class UnidadFormDto
{
    public int? UnidadId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Placas { get; set; }
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
}

public class UnidadCreateUpdateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Placas { get; set; }
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
}
