using NationalParkTours.API.Core.Endpoints;

namespace NationalParkTours.API.Core.Extensions
{
    public static class EndpointDefinitionExtensions
    {
        public static void MapEndpointDefinitions(this IEndpointRouteBuilder endpoints)
        {
            var endpointDefinitions = typeof(Program).Assembly
                .GetTypes()
                .Where(t => typeof(IEndpointDefinition).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                .Select(Activator.CreateInstance)
                .Cast<IEndpointDefinition>();

            foreach (var endpointDefinition in endpointDefinitions)
            {
                endpointDefinition.MapEndpoints(endpoints);
            }
        }
    }
}
