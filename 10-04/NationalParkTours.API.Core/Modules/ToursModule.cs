using Carter;
using Carter.Response;
using NationalParkTours.API.Core.DataAccess.Core;

namespace NationalParkTours.API.Core.Modules
{
    public class ToursModule : CarterModule
    {
        public override void AddRoutes(IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup("/api-min/tour")
                .WithGroupName("modern")
                .WithTags("Tour")
                .WithOpenApi();
                //.RequireAuthorization();

            group.MapGet("", (HttpResponse resp, AppDbContextCore context) =>
            {
                var tours = context.Tours.ToList();
                return resp.Negotiate(tours);
            });
        }
    }
}