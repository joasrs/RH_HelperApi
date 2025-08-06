using Domain.Interfaces;
using MediatR;

namespace Application.Handlers.Queries.Status.BuscarStatus
{
    public class BuscarStatusHandler : IRequestHandler<BuscarStatusRequest, IEnumerable<BuscarStatusResponse>>
    {
        IStatusRepositorio _statusRepositorio;

        public BuscarStatusHandler(IStatusRepositorio statusRepositorio)
        {
            _statusRepositorio = statusRepositorio;
        }

        public Task<IEnumerable<BuscarStatusResponse>> Handle(BuscarStatusRequest request, CancellationToken cancellationToken)
        {
            var response = _statusRepositorio.ObterTodos().Select(c => new BuscarStatusResponse { 
                Id = c.Id,
                Descricao = c.Descricao,
                Cor = c.Cor,
            });

            return Task.FromResult(response);
        }
    }
}
