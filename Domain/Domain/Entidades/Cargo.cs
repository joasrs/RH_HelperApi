namespace Domain.Entidades;

public partial class Cargo
{
    public int Id { get; set; }

    public string Descricao { get; set; } = null!;

    public double MediaSalarial { get; set; }

    public int? VagasAbertas { get; set; }

    public DateTime? Ativo { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int? UsuarioId { get; set; }

    public virtual ICollection<Candidato> Candidatos { get; set; } = new List<Candidato>();

    public virtual Usuario? Usuario { get; set; }
}
