using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ASP.NET_MVC_Project__.NET_Framework_.Filters
{
    public class AdminFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (HttpContext.Current.Session["admin"] == null ||
                HttpContext.Current.Session["admin"].ToString() != "True")
            {
                filterContext.Result = new RedirectResult("/Account/Login");
            }
        }
    }
}