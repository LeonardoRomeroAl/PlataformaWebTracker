namespace Seguimiento.Domain.Entities;

public class UsuarioSeguimiento
{
    public int UsuarioId { get; set; }
    public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Rol { get; set; } = null!; // 'ADMIN', 'TRANSPORTISTA'
    public bool Activo { get; set; } = true;

    public ICollection<Transportista> Transportistas { get; set; } = new List<Transportista>();
}

public class Transportista
{
    public int TransportistaId { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Telefono { get; set; }
    public int? Edad { get; set; }
    public string? Email { get; set; }
    public int? UsuarioId { get; set; }
    public bool Activo { get; set; } = true;

    public UsuarioSeguimiento? Usuario { get; set; }
    public ICollection<AsignacionUnidad> Asignaciones { get; set; } = new List<AsignacionUnidad>();
    public ICollection<Envio> Envios { get; set; } = new List<Envio>();
}

public class UnidadTransporte
{
    public int UnidadId { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Placas { get; set; }
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<AsignacionUnidad> Asignaciones { get; set; } = new List<AsignacionUnidad>();
    public ICollection<Envio> Envios { get; set; } = new List<Envio>();
    public ICollection<PosicionUnidad> Posiciones { get; set; } = new List<PosicionUnidad>();
}

public class AsignacionUnidad
{
    public int AsignacionId { get; set; }
    public int UnidadId { get; set; }
    public int TransportistaId { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }

    public UnidadTransporte Unidad { get; set; } = null!;
    public Transportista Transportista { get; set; } = null!;
}

public class Envio
{
    public int EnvioId { get; set; }
    public int? UnidadId { get; set; }
    public int? TransportistaId { get; set; }

    public int? DoctoVeId { get; set; }
    public string? Folio { get; set; }
    public string? TipoDocto { get; set; }

    public string Origen { get; set; } = null!; // APP_CARRITO, MICROSIP_MANUAL, etc.

    public string? NombreReceptor { get; set; }
    public string? DireccionLinea1 { get; set; }
    public string? DireccionLinea2 { get; set; }
    public string? Ciudad { get; set; }
    public string? Estado { get; set; }
    public string? CP { get; set; }
    public double? LatitudDestino { get; set; }
    public double? LongitudDestino { get; set; }

    public DateTime FechaCreacion { get; set; }
    public string Estatus { get; set; } = "Pendiente"; // Pendiente/EnRuta/Entregado/Cancelado
    public string? Notas { get; set; }

    public UnidadTransporte? Unidad { get; set; }
    public Transportista? Transportista { get; set; }
    public ICollection<PosicionUnidad> Posiciones { get; set; } = new List<PosicionUnidad>();
}

public class PosicionUnidad
{
    public int PosicionId { get; set; }
    public int UnidadId { get; set; }
    public int? EnvioId { get; set; }
    public double Latitud { get; set; }
    public double Longitud { get; set; }
    public DateTime FechaHora { get; set; }
    public string Origen { get; set; } = null!; // APP_TRANSPORTISTA, etc.

    public UnidadTransporte Unidad { get; set; } = null!;
    public Envio? Envio { get; set; }
}
