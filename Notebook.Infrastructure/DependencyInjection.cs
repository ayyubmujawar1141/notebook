using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notebook.Application.Repositories.Notes;
using Notebook.Application.Repositories.Users;
using Notebook.Infrastructure.Repositories.Notes;
using Notebook.Infrastructure.Repositories.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notebook.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfraLayer(this IServiceCollection services,IConfiguration configuration)
        {
            var DbConnectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(DbConnectionString));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<INoteRepository, NoteRepository>();
            return services;
        }
    }
}
