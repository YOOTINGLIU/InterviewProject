using BidApi.Models;
using BidApi.Services;
using BidApi.Services.OrderService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using HttpPostAttribute = System.Web.Mvc.HttpPostAttribute;

namespace BidApi.Controllers
{
    public class OrderController : ApiController
    {
        private readonly OrderService _orderService;
        private Common common;

        public OrderController(OrderService orderService)
        {
            common = new Common();

            _orderService = orderService;
        }
        /// <summary>
        /// 買家取得已完成訂單列表
        /// </summary>
        /// <param name="buyerId"></param>
        /// <param name="pages"></param>
        /// <param name="searchDate"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> BuyerOrderListGetAsync(string buyerId, int pages = 1, DateTime? searchDate = null)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _orderService.BuyerOrderListGetAsync(buyerId, pages, searchDate);
                var response = new APIBaseResponse(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("OrderController", "BuyerOrderListGetAsync", $"ErrorMsg:{ex.Message}", true);
                return Ok(new APIBaseResponse(ex.Message));
            }
        }
        /// <summary>
        /// 取得訂單詳細資料
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> OrderDetailGetAsync(int storeProductId)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _orderService.OrderDetailGetAsync(storeProductId);
                var response = new APIBaseResponse(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("OrderController", "OrderDetailGetAsync", $"ErrorMsg:{ex.Message}", true);
                return Ok(new APIBaseResponse(ex.Message));
            }
        }

    }
}