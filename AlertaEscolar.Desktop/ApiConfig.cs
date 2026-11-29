
namespace AlertaEscolar.Desktop
{
    public static class ApiConfig
    {
        // DIRECCION DE LA API EN RENDER
        public const string BaseUrl =
            "https://alerta-escolar.onrender.com";

        // DIRECCION BASE PARA HTTPCLIENT
        public static Uri BaseAddress =>
            new Uri(BaseUrl + "/");

        // CONSTRUIR DIRECCIONES DE LOS ENDPOINTS
        public static string ObtenerUrl(string ruta)
        {
            return $"{BaseUrl}/{ruta.TrimStart('/')}";
        }
    }
}
