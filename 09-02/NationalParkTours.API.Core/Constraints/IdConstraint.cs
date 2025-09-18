using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace NationalParkTours.API.Constraints
{
    public class IdConstraint : IRouteConstraint
    {
        public bool Match(HttpContext httpContext, IRouter route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (!values.TryGetValue(routeKey, out var value) || value == null)
                return false;

            try
            {
                return Convert.ToInt32(value) > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}