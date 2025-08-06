namespace Domain.Entidades;

public partial class Usuario
{
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Senha { get; set; } = null!;

    public string? UrlImagemPerfil { get; set; }

    public bool? Admin { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Candidato> Candidatos { get; set; } = new List<Candidato>();

    public virtual ICollection<Cargo> Cargos { get; set; } = new List<Cargo>();

    public virtual ICollection<Status> Statuses { get; set; } = new List<Status>();
}
