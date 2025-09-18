using NationalParkTours.API.Core.DataAccess.Core;

namespace NationalParkTours.API.Core.Endpoints
{
    public class BookingEndpoints : IEndpointDefinition
    {
        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet("/api-min/booking", (AppDbContextCore context) =>
            {
                return context.Bookings.ToList();
            }).WithGroupName("modern").WithTags("Booking").WithOpenApi();

            endpoints.MapGet("/api-min/booking/{id:int}", async (AppDbContextCore context, int id) =>
            {
                var booking = await context.Bookings.FindAsync(id);
                if (booking == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(booking);
            }).WithGroupName("modern").WithTags("Booking").WithOpenApi();
        }
    }
}