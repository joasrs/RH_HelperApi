using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Application.Handlers.Queries.Status.BuscarStatus
{
    public class BuscarStatusRequest : IRequest<IEnumerable<BuscarStatusResponse>>
    {
    }
}
