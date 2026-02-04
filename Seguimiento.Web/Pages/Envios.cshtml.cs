using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EnviosModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public EnviosModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public List<EnvioDto>? Envios { get; set; }
    public List<TransportistaEnvioDto> TransportistasActivos { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        await CargarEnviosAsync();
        await CargarTransportistasActivosAsync();
    }

    public async Task<IActionResult> OnPostAsignarAsync(int envioId, int? transportistaId)
    {
        if (!transportistaId.HasValue || transportistaId.Value <= 0)
        {
            ErrorMessage = "Debe seleccionar un transportista.";
            await CargarEnviosAsync();
            await CargarTransportistasActivosAsync();
            return Page();
        }

        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            var body = new { transportistaId = transportistaId.Value };
            var response = await client.PutAsJsonAsync($"/api/Seguimiento/envios/{envioId}/asignar", body);

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Error al asignar transportista: {response.StatusCode}";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        await CargarEnviosAsync();
        await CargarTransportistasActivosAsync();
        return Page();
    }

    private async Task CargarEnviosAsync()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            // Puedes filtrar por estatus si quieres solo los pendientes:
            // var response = await client.GetAsync("/api/Seguimiento/envios?estatus=EN%20ESPERA%20ASIG");
            var response = await client.GetAsync("/api/Seguimiento/envios");

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Error al consultar envíos: {response.StatusCode}";
                Envios = new List<EnvioDto>();
                return;
            }

            var data = await response.Content.ReadFromJsonAsync<List<EnvioDto>>();
            Envios = data ?? new List<EnvioDto>();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Envios = new List<EnvioDto>();
        }
    }

    private async Task CargarTransportistasActivosAsync()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            var response = await client.GetAsync("/api/Seguimiento/transportistas");

            if (!response.IsSuccessStatusCode)
            {
                TransportistasActivos = new List<TransportistaEnvioDto>();
                return;
            }

            var data = await response.Content.ReadFromJsonAsync<List<TransportistaEnvioDto>>();
            TransportistasActivos = (data ?? new List<TransportistaEnvioDto>())
                .Where(t => t.Activo == "1" || t.Activo == "S")
                .ToList();
        }
        catch
        {
            TransportistasActivos = new List<TransportistaEnvioDto>();
        }
    }
}

public class EnvioDto
{
    public int EnvioId { get; set; }
    public int ClienteId { get; set; }
    public string? ClienteNombre { get; set; }
    public string? DireccionLinea1 { get; set; }
    public string? DireccionLinea2 { get; set; }
    public string? Ciudad { get; set; }
    public string? Estado { get; set; }
    public string? Cp { get; set; }
    public string? DestinatarioNombre { get; set; }
    public string? DestinatarioTelefono { get; set; }
    public double? DestinoLatitud { get; set; }
    public double? DestinoLongitud { get; set; }
    public int? TransportistaId { get; set; }
    public int? UnidadId { get; set; }
    public string? Estatus { get; set; }
    public DateTime FechaCreacion { get; set; }
    public int? TiempoEstimadoMin { get; set; }
    public string? Notas { get; set; }
}

public class TransportistaEnvioDto
{
    public int TransportistaId { get; set; }
    public string? Nombre { get; set; }
    public int? UnidadId { get; set; }
    public string? Activo { get; set; }
}
