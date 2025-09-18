using NationalParkTours.API.Core.DataAccess.Core;

namespace NationalParkTours.API.Core.Endpoints
{
    public class TourEndpoints : IEndpointDefinition
    {
        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet("/api-min/tour", (AppDbContextCore context) =>
            {
                return context.Tours.ToList();
            }).WithGroupName("modern").WithTags("Tour").WithOpenApi();
        }
    }
}