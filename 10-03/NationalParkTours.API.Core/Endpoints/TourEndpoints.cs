using NationalParkTours.API.Core.DataAccess.Core;
using NationalParkTours.API.Core.DataAccess.Core.Models;

namespace NationalParkTours.API.Core.Endpoints
{
    //public class TourEndpoints : IEndpointDefinition
    //{
    //    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    //    {
    //        var group = endpoints.MapGroup("/api-min/tour")
    //            .WithGroupName("modern")
    //            .WithTags("Tour")
    //            .WithOpenApi();
    //            //.RequireAuthorization();

    //        group.MapGet("", (HttpContext httpContext, AppDbContextCore context) =>
    //        {
    //            var tours = context.Tours.ToList();

    //            // Check if XML is requested
    //            var acceptHeader = httpContext.Request.Headers.Accept.ToString();
    //            if (!string.IsNullOrEmpty(acceptHeader) &&
    //                acceptHeader.Contains("application/xml", StringComparison.OrdinalIgnoreCase))
    //            {
    //                var serializer = new System.Xml.Serialization.XmlSerializer(typeof(List<Tour>));
    //                using var stringWriter = new StringWriter();
    //                serializer.Serialize(stringWriter, tours);
    //                return Results.Content(stringWriter.ToString(), "application/xml");
    //            }

    //            // Default to JSON
    //            return Results.Ok(tours);
    //        });
    //    }
    //}
}