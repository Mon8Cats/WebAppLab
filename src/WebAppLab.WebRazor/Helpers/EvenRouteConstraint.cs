
namespace WebAppLab.WebRazor.Helpers;

public class EvenRouteConstraint : IRouteConstraint
{
    public bool Match(HttpContext? httpContext, IRouter? route, string routeKey
        , RouteValueDictionary values, RouteDirection routeDirection)
    {
        int id;
        //if(Int32.TryParse(values[routeKey]?.ToString(), out id))
        if (Int32.TryParse(values["id"]?.ToString(), out id))
        {
            return id % 2 == 0;
        }

        return false;
    }
}
