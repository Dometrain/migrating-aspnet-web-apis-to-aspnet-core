namespace NationalParkTours.API.Core.Endpoints
{
    public interface IEndpointDefinition
    {
        void MapEndpoints(IEndpointRouteBuilder endpoints);
    }
}