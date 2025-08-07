using BidApi.Models;
using BidApi.Services;
using BidApi.Services.BiddingService;
using BidApi.Services.BiddingService.BiddingDTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using HttpPostAttribute = System.Web.Mvc.HttpPostAttribute;
namespace BidApi.Controllers
{
    public class BiddingController : ApiController
    {
        private readonly BiddingService _biddingService;
        private Common common;
        public BiddingController(BiddingService biddingService)
        {
            common = new Common();
            _biddingService = biddingService;
        }
        /// <summary>
        /// 競標商品
        /// </summary>
        /// <param name="biddingDto"></param>
        /// <returns>是否成功</returns>
        [HttpPost]
        public async Task<IHttpActionResult> BiddingProductAsync(BiddingDto biddingDto)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _biddingService.BiddingProductAsync(biddingDto);
                var response = new APIBaseResponse((int)APIStatus.Success ,result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("BiddingController", "BiddingProductAsync", $"ErrorMSG{ex.Message}", true);
                return Ok(new APIBaseResponse(ex.Message));
            }
        }
        /// <summary>
        /// 取得競標紀錄包含人名
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetBidderInfoListAsync(int storeProductId)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _biddingService.GetBidderInfoListAsync(storeProductId);
                var response = new APIBaseResponse(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("BiddingController", "GetBidderInfoListAsync", $"ErrorMSG{ex.Message}", true);
                return Ok(new APIBaseResponse(ex.Message));
            }
        }

    }
}