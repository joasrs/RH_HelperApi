using Application.Handlers.Queries.Cargo.BuscarCargos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace RhHelperApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CargoController : ControllerBase
    {
        IMediator _mediator;

        public CargoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("/BuscarCargos")]

        public IEnumerable<BuscarCargosResponse> BuscarCargos([FromRoute]BuscarCargosRequest request)
        {
            return _mediator.Send(request).Result;
        }

        // GET api/<Cargo>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<Cargo>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<Cargo>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<Cargo>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
