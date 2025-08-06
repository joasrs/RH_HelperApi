using Domain.Entidades;
using Domain.Interfaces.Base;

namespace Domain.Interfaces
{
    public interface ICandidatoRepositorio : IRepositorioBase<Candidato>
    {
        IEnumerable<Candidato> ObterCandidatos(int idUsuario);
    }
}
