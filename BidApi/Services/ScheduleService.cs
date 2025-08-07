using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace BidApi.Services
{

    public class ScheduleService : IJob
    {
        private readonly ProductService _productService;

        public ScheduleService(ProductService productService)
        {
            _productService = productService;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await _productService.ProductChangeStatusSchedule();
            //throw new NotImplementedException();
        }
    }
}