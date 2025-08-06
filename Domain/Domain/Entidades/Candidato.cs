namespace Domain.Entidades;

public partial class Candidato
{
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public DateTime DataNascimento { get; set; }

    public string Cpf { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefone { get; set; } = null!;

    public string? CidadeNaturalidade { get; set; }

    public string Endereco { get; set; } = null!;

    public int? Status { get; set; }

    public string? ObsStatus { get; set; }

    public string? Curriculo { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int? UsuarioId { get; set; }

    public int? CargoId { get; set; }

    public int? StatusId { get; set; }

    public virtual Cargo? Cargo { get; set; }

    public virtual Status? StatusNavigation { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
