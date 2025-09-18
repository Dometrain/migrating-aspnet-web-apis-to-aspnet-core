using Microsoft.AspNetCore.Mvc;
using NationalParkTours.API.Core.DataAccess.Core;

namespace NationalParkTours.API.Core.Endpoints
{
    public class BookingEndpoints : IEndpointDefinition
    {
        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup("/api-min/booking")
                            .WithGroupName("modern")
                            .WithTags("Booking")
                            .WithOpenApi()
                            .RequireAuthorization();

            group.MapGet("", (AppDbContextCore context) =>
            {
                return context.Bookings.ToList();
            });

            group.MapGet("/{id:int}", async (AppDbContextCore context, int id, HttpContext httpContext) =>
            {
                var booking = await context.Bookings.FindAsync(id);
                if (booking == null)
                {
                    return Results.NotFound(new ProblemDetails
                    {
                        Status = StatusCodes.Status404NotFound,
                        Title = "Booking Not Found",
                        Detail = $"No booking with id {id} exists.",
                        Instance = httpContext.Request.Path
                    });
                }
                return Results.Ok(booking);
            });
        }
    }
}