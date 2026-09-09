using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarBucks.Infraestructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPercistence(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            services.AddDbContext<StarBucksDbContext>(
                opt =>
                {
                    opt.UseSqlite(configuration.GetConnectionString("SqliteDatabase"));
                }
            );

            return services;
        }
    }
}
