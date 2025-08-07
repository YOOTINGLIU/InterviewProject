using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using Unity.AspNet.WebApi;


namespace BidApi
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API 設定和服務
            //var container = new Unity.UnityContainer();
            //UnityConfig.RegisterTypes(container);
            //config.DependencyResolver = new UnityDependencyResolver(container);

            // Web API 路由
            config.MapHttpAttributeRoutes();

         
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
