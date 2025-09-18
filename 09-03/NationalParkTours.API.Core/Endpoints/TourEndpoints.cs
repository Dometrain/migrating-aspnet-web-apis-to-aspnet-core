using NationalParkTours.API.Core.DataAccess.Core;

namespace NationalParkTours.API.Core.Endpoints
{
    public class TourEndpoints : IEndpointDefinition
    {
        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup("/api-min/tour")
                .WithGroupName("modern")
                .WithTags("Tour")
                .WithOpenApi()
                .RequireAuthorization();

            group.MapGet("", (AppDbContextCore context) =>
            {
                return context.Tours.ToList();
            });
        }
    }
}