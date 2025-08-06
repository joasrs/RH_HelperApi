using Application.Handlers.Queries.Candidato.BuscarCandidatos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace RhHelperApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidatoController : ControllerBase
    {
        IMediator _mediator;

        public CandidatoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]

        public IEnumerable<BuscarCandidatoResponse> BuscarCandidatos([FromRoute]BuscarCandidatoRequest request)
        {
            return _mediator.Send(request).Result;
        }

        // GET api/<Candidato>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<Candidato>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<Candidato>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<Candidato>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
