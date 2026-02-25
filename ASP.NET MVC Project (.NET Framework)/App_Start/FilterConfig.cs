using System.Web;
using System.Web.Mvc;

namespace ASP.NET_MVC_Project__.NET_Framework_
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
