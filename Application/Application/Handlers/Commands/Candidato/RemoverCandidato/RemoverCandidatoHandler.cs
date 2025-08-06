using Domain.Interfaces;
using MediatR;

namespace Application.Handlers.Commands.Candidato.RemoverCandidato
{
    public class RemoverCandidatoHandler : IRequestHandler<RemoverCandidatoRequest, RemoverCandidatoResponse>
    {
        private readonly ICandidatoRepositorio _candidatoRepository;

        public RemoverCandidatoHandler(ICandidatoRepositorio candidatoRepository)
        {
            _candidatoRepository = candidatoRepository;
        }

        public Task<RemoverCandidatoResponse> Handle(RemoverCandidatoRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var candidato = _candidatoRepository.ObterPorId(request.IdCandidato);
                
                if(candidato != null)
                    _candidatoRepository.Remover(candidato);

                return Task.FromResult(new RemoverCandidatoResponse(true));
            }
            catch (Exception ex)
            {
                return Task.FromResult(new RemoverCandidatoResponse(false));
            }
        }
    }
}
