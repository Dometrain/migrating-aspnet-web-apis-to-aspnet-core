using Carter;
using Carter.Response;
using NationalParkTours.API.Core.DataAccess.Core;
using Microsoft.Net.Http.Headers;

namespace NationalParkTours.API.Core.Modules
{
    public class ToursModule : CarterModule
    {
        public override void AddRoutes(IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup("/api-min/tour")
                .WithGroupName("modern")
                .WithTags("Tour")
                .WithOpenApi()
                .RequireRateLimiting("5-per-min")
                .RequireAuthorization();

            group.MapGet("", (HttpResponse resp, AppDbContextCore context, HttpContext httpContext) =>
            {
                httpContext.Response.GetTypedHeaders().CacheControl = new()
                {
                    Public = true,
                    MaxAge = TimeSpan.FromSeconds(60)
                };
                httpContext.Response.Headers.CacheControl = "public,max-age=60"; // keep it obvious
                httpContext.Response.Headers.Vary = "Accept";

                var tours = context.Tours.ToList();
                return resp.Negotiate(tours);
            }).CacheOutput("60Sec");
        }
    }
}