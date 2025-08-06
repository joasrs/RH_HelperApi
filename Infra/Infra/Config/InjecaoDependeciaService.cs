using Domain.Interfaces;
using Infra.Repositorios;
using Microsoft.Extensions.DependencyInjection;

namespace Infra.Config
{
    public static class InjecaoDependeciaService
    {
        public static void AddInjecaoDependecia(this IServiceCollection services)
        {
            services.AddScoped<ICandidatoRepositorio, CandidatoRepositorio>();
            services.AddScoped<ICargoRepositorio, CargoRepositorio>();
            services.AddScoped<IStatusRepositorio, StatusRepositorio>();
        }
    }
}
