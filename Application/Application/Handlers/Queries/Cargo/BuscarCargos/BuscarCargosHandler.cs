using Domain.Interfaces;
using MediatR;

namespace Application.Handlers.Queries.Cargo.BuscarCargos
{
    public class BuscarCargosHandler : IRequestHandler<BuscarCargosRequest, IEnumerable<BuscarCargosResponse>>
    {
        ICargoRepositorio _cargoRepositorio;

        public BuscarCargosHandler(ICargoRepositorio cargoRepositorio)
        {
            _cargoRepositorio = cargoRepositorio;
        }

        public Task<IEnumerable<BuscarCargosResponse>> Handle(BuscarCargosRequest request, CancellationToken cancellationToken)
        {
            var response = _cargoRepositorio.ObterTodos()
                .Select(c => new BuscarCargosResponse { 
                    Id = c.Id,
                    Descricao = c.Descricao,
                });

            return Task.FromResult(response);
        }
    }
}
