using Domain.Entidades;
using Domain.Interfaces;
using Infra.Context;
using Infra.Repositorios.Base;

namespace Infra.Repositorios
{
    public class CandidatoRepositorio : RepositorioBase<Candidato>, ICandidatoRepositorio
    {
        public CandidatoRepositorio(RhHelperContext context)
            : base(context)
        {
        }

        public IEnumerable<Candidato> ObterCandidatos(int idUsuario)
        {
            return DbSet.Where(c => c.UsuarioId == idUsuario).ToList();
        }
    }
}
