using Domain.Interfaces;
using MediatR;

namespace Application.Handlers.Queries.Candidato.BuscarCandidatos
{
    public class BuscarCandidatoHandler : IRequestHandler<BuscarCandidatoRequest, IEnumerable<BuscarCandidatoResponse>>
    {
        ICandidatoRepositorio _candidatoRepositorio;

        public BuscarCandidatoHandler(ICandidatoRepositorio candidatoRepositorio)
        {
            _candidatoRepositorio = candidatoRepositorio;
        }

        public Task<IEnumerable<BuscarCandidatoResponse>> Handle(BuscarCandidatoRequest request, CancellationToken cancellationToken)
        {
            var response = _candidatoRepositorio.ObterCandidatos(1).Select(c => new BuscarCandidatoResponse { 
                Id = c.Id,
                Nome = c.Nome,
                Email = c.Email,
                Telefone = c.Telefone,
                CPF = c.Cpf,
                DataNascimento = c.DataNascimento,
                Cidade = c.CidadeNaturalidade,
            });

            return Task.FromResult(response);
        }
    }
}
