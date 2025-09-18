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

            group.MapGet("/{id:int}", async (AppDbContextCore context, int id) =>
            {
                var booking = await context.Bookings.FindAsync(id);
                if (booking == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(booking);
            });
        }
    }
}