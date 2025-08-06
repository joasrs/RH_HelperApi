namespace Application.Handlers.Commands.Candidato.RemoverCandidato
{
    public class RemoverCandidatoResponse
    {
        public bool Removido { get; set; }

        public RemoverCandidatoResponse(bool removido)
        {
            Removido = removido;
        }

    }
}
