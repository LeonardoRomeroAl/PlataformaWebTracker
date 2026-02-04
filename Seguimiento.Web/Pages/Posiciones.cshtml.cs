using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class PosicionesModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PosicionesModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public int UnidadId { get; set; }
    public string? UnidadNombre { get; set; }
    public List<PosicionDto> Posiciones { get; set; } = new();
    public string? ErrorMessage { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? Desde { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? Hasta { get; set; }

    public async Task OnGetAsync(int unidadId, string? unidadNombre)
    {
        UnidadId = unidadId;
        UnidadNombre = unidadNombre;

        if (unidadId <= 0)
        {
            ErrorMessage = "unidadId inválido";
            return;
        }

        try
        {
            var client = _httpClientFactory.CreateClient("MicrosipApi");
            var url = $"/api/Seguimiento/posiciones?unidadId={unidadId}";

            if (Desde.HasValue)
            {
                var desdeStr = Uri.EscapeDataString(Desde.Value.ToString("O"));
                url += $"&desde={desdeStr}";
            }

            if (Hasta.HasValue)
            {
                var hastaStr = Uri.EscapeDataString(Hasta.Value.ToString("O"));
                url += $"&hasta={hastaStr}";
            }

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Error al consultar posiciones: {response.StatusCode}";
                return;
            }

            var data = await response.Content.ReadFromJsonAsync<List<PosicionDto>>();
            Posiciones = data ?? new List<PosicionDto>();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }
}

public class PosicionDto
{
    public int PosicionId { get; set; }
    public int UnidadId { get; set; }
    public int? EnvioId { get; set; }
    public double Latitud { get; set; }
    public double Longitud { get; set; }
    public DateTime FechaHora { get; set; }
    public string? Origen { get; set; }
}
