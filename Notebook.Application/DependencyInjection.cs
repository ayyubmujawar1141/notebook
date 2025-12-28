using Microsoft.Extensions.DependencyInjection;
using Notebook.Application.Services.Implementations.Notes;
using Notebook.Application.Services.Implementations.Users;
using Notebook.Application.Services.Interfaces.Notes;
using Notebook.Application.Services.Interfaces.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notebook.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<INoteService, NoteService>();
            return services;
        }
    }
}
