using Application.Handlers.Queries.Status.BuscarStatus;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace RhHelperApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusController : ControllerBase
    {
        IMediator _mediator;

        public StatusController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("/BuscarStatus")]

        public IEnumerable<BuscarStatusResponse> BuscarStatus([FromRoute] BuscarStatusRequest request)
        {
            return _mediator.Send(request).Result;
        }

        // GET api/<Status>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<Status>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<Status>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<Status>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
