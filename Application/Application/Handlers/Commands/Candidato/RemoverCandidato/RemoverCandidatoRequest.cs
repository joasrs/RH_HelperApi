using MediatR;

namespace Application.Handlers.Commands.Candidato.RemoverCandidato
{
    public class RemoverCandidatoRequest : IRequest<RemoverCandidatoResponse>
    {
        public int IdCandidato { get; set; }
    }
}
