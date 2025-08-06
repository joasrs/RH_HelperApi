using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Application.Handlers.Queries.Cargo.BuscarCargos
{
    public class BuscarCargosRequest : IRequest<IEnumerable<BuscarCargosResponse>>
    {
    }
}
