namespace NationalParkTours.API.Config
{
    public static class GlobalConfig
    {
        public static string Secret { get; set; } = "2da264b336f1431cb19e80217dcce057aca365a44f554e17add6daaf3875af92";
        public static string Audience { get; set; } = "national-park-tours-audience";
        public static string Issuer { get; set; } = "national-park-tours-issuer";
    }
}