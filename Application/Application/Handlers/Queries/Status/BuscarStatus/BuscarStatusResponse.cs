using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Handlers.Queries.Status.BuscarStatus
{
    public class BuscarStatusResponse
    {
        public int Id { get; set; }
        public string? Descricao { get; set; }
        public string? Cor { get; set; }
    }
}
