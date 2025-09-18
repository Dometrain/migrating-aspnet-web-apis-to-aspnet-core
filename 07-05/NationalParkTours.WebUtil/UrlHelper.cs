using System.Web;

namespace NationalParkTours.WebUtil { 
public static class UrlHelper
{
    public static string Encode(string value)
    {
        return HttpUtility.UrlPathEncode(value);
    }
}
}