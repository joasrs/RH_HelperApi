using Domain.Entidades;
using Domain.Interfaces;
using Infra.Context;
using Infra.Repositorios.Base;

namespace Infra.Repositorios
{
    public class CargoRepositorio : RepositorioBase<Cargo>, ICargoRepositorio
    {
        public CargoRepositorio(RhHelperContext context)
            : base(context)
        {
        }
    }
}
