using ApplicationCore.Entities;
using BidApi.Models;
using BidApi.Models.Store.StoreDTO;
using BidApi.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using HttpPostAttribute = System.Web.Mvc.HttpPostAttribute;

namespace BidApi.Controllers
{
    public class StoreController : ApiController
    {
        private readonly StoreService _storeService;
        private Common common;

        public StoreController(StoreService storeService)
        {
            common = new Common();
            _storeService = storeService;
        }


        /// <summary>
        /// 取得商店資料
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> StoreDataGetAsync(int shopId)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _storeService.StoreDataGetAsync(shopId);
                var response = new APIBaseResponse(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("StoreController", "StoreDataGetAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }
        }
        /// <summary>
        /// 建立或更新商家資料
        /// </summary>
        /// <param name="storeDto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IHttpActionResult> StoreDataCreateOrUpdateAsync(CreateStoreDto storeDto)
        {
           
            
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _storeService.StoreDataCreateOrUpdateAsync(storeDto);
                var response = new APIBaseResponse((int)APIStatus.Success, result);
                return Ok(response);

            }
            catch (Exception ex)
            {
                common.WriteLog("StoreController", "StoreDataCreateOrUpdateAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }
        }
        /// <summary>
        /// 確認商家資料是否齊全
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> StoreDataCheckAsync(int shopId)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _storeService.StoreDataCheckAsync(shopId);
                var response = new APIBaseResponse(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("StoreController", "StoreDataCheckAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }

        }
    }
}