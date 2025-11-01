using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreeTier.DAL.Common
{
    public static class ModularDataAccessLayer
    {
        public static IServiceCollection AddInDAL(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeRepo, IEmployeeRepo>();
            return services;
        }
    }
}
