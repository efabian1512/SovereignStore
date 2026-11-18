using Microsoft.Extensions.DependencyInjection;
using MediatR;
using System.Reflection;
using FluentValidation;

namespace SovereignStore.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            // 1. Automatically register all FluentValidation validators in this assembly
            services.AddValidatorsFromAssembly(assembly);

            // 2. Register MediatR and wire up your ValidationBehavior pipeline automatically
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);
                cfg.AddOpenBehavior(typeof(Common.Behaviors.ValidationBehavior<,>));
            });

            return services;
        }
    }
}
