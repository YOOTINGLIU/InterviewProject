using BidApi.Services;
using Quartz;
using Quartz.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace BidApi
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

          
            #region 排程用
            //ISchedulerFactory schedulerFactory = new StdSchedulerFactory();
            //IScheduler scheduler = schedulerFactory.GetScheduler();

            //// 建立一個工作
            //IJobDetail job = JobBuilder.Create<ScheduleService>()
            //                           .WithIdentity("MyJob", "Group1")
            //                           .Build();

            //// 建立一個每3分鐘觸發一次的觸發器
            //ITrigger trigger = TriggerBuilder.Create()
            //                                 .WithIdentity("MyTrigger", "Group1")
            //                                 .StartNow()
            //                                 .WithSimpleSchedule(x => x
            //                                     .WithIntervalInMinutes(3)
            //                                     .RepeatForever())
            //                                 .Build();

            //// 排程工作與觸發器
            //scheduler.ScheduleJob(job, trigger);

            //// 開始排程
            //scheduler.Start();
            #endregion

        }
        /// <summary>
        /// 允許前端網頁訪問
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            string origin = HttpContext.Current.Request.Headers["Origin"];

            if (!string.IsNullOrEmpty(origin))
            {
                HttpContext.Current.Response.AddHeader("Access-Control-Allow-Origin", origin);
                HttpContext.Current.Response.AddHeader("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
                HttpContext.Current.Response.AddHeader("Access-Control-Allow-Headers", "Content-Type, Accept");
                HttpContext.Current.Response.AddHeader("Access-Control-Allow-Credentials", "true");
            }
            if (Request.HttpMethod == "OPTIONS")
            {
                Response.StatusCode = 200;
                Response.End();
            }
        }
    }
}
