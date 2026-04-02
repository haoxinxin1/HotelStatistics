using System.Net;

namespace HotelStatistics.WebApi
{
    public static class ApplicationData
    {

        private static string cookieXC = string.Empty;
        public static string CookieValueXC
        {
            get
            {
                var cookieFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cookiefileXC");
                if (System.IO.File.Exists(cookieFilePath))
                    cookieXC = System.IO.File.ReadAllText(cookieFilePath);
                return cookieXC;
            }
            set
            {

                var cookieFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cookiefileXC");
                if (!System.IO.File.Exists(cookieFilePath))
                {
                    using var _ = System.IO.File.Create(cookieFilePath);
                }
                System.IO.File.WriteAllText(cookieFilePath, value);
                cookieXC = value;
            }
        }
    }
}
