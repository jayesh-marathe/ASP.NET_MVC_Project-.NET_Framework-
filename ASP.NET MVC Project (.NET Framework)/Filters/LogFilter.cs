using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Web.Mvc;

namespace ASP.NET_MVC_Project__.NET_Framework_.Filters
{
    public class LogFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            string path = HttpContext.Current.Server.MapPath("~/log.txt");

            File.AppendAllText(path,
                DateTime.Now + " - " +
                filterContext.ActionDescriptor.ActionName + "\n");
        }
    }
}