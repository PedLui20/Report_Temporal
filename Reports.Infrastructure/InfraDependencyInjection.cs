using Microsoft.Extensions.DependencyInjection;
using Reports.Domain.GTH.Contracts.Infra;
using Reports.Domain.MGT.Contracts.Infra;
using Reports.Domain.REST.Contracts.Infra;
using Reports.Infrastructure.GTH;
using Reports.Infrastructure.MGT;
using Reports.Infrastructure.Helpers;
using Reports.Infrastructure.REST;
using Reports.Domain.CRM.Contracts.Infra;
using Reports.Infrastructure.CRM;

namespace Reports.Infrastructure
{
    public static class InfraDependencyInjection
    {
        public static void AddInfrastructureModule(this IServiceCollection services)
        {
            services.AddSingleton<DBStringsConn>();
            services.AddScoped<IGTHReader, GTHReader>();         
            services.AddScoped<IMGTReader, MGTReader>();
            services.AddScoped<IRESTReader, RESTReder>();
            services.AddScoped<ICRMReader, CRMReader>();
        }
    }

}
