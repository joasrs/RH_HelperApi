using Domain.Entidades;
using Domain.Interfaces;
using Infra.Context;
using Infra.Repositorios.Base;

namespace Infra.Repositorios
{
    public class StatusRepositorio : RepositorioBase<Status>, IStatusRepositorio
    {
        public StatusRepositorio(RhHelperContext context)
            : base(context)
        {
        }
    }
}
