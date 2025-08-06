using MediatR;

namespace Application.Handlers.Queries.Candidato.BuscarCandidatos
{
    public class BuscarCandidatoRequest : IRequest<IEnumerable<BuscarCandidatoResponse>>
    {
    }
}
