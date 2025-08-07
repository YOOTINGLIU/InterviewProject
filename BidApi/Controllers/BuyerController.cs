using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Threading.Tasks;
using System.Web.Http;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using HttpPostAttribute = System.Web.Mvc.HttpPostAttribute;
using BidApi.Services.BuyerService;
using BidApi.Models;
using BidApi.Services.BuyerService.BuyerDto;
using BidApi.Services;

namespace BidApi.Controllers
{
    public class BuyerController : ApiController
    {
        private readonly BuyerService _buyerService;
        private Common common;

        public BuyerController(BuyerService buyerService)
        {
            common = new Common();
            _buyerService = buyerService;
        }
        /// <summary>
        /// 買家登入
        /// </summary>
        /// <param name="buyerId"></param>
        /// <param name="buyerName"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IHttpActionResult> BuyerLoginAsync(BuyerLoginDto buyerLoginDto)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _buyerService.BuyerLoginAsync(buyerLoginDto.BuyerId, buyerLoginDto.BuyerName);
                var response = new APIBaseResponse((int)APIStatus.Success, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("BuyerController", "BuyerLoginAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }
        }
        /// <summary>
        /// 檢查買家是否通過驗證
        /// </summary>
        /// <param name="buyerId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> BuyerCheckVerifyAsync(string buyerId)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _buyerService.BuyerCheckVerifyAsync(buyerId);
                var response = new APIBaseResponse(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("BuyerController", "BuyerCheckVerifyAsync", $"ErrorMsg:{ex.Message}", true);
                return Ok(new APIBaseResponse(ex.Message));
            }
        }
        /// <summary>
        /// 買家請求簡訊驗證碼
        /// </summary>
        /// <param name="buyerDto"></param>
        /// <returns>true or flase</returns>
        [HttpPost]
        public async Task<IHttpActionResult> BuyerRequestSMSCodeAsync(BuyerRequestSMSCodeDto buyerDto)
        {
            try
            {
                new Common().WriteLog("BuyerRequestSMSCode", "BuyerRequestSMSCode", "請求", true);
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _buyerService.BuyerRequestSMSCodeAsync(buyerDto.BuyerId, buyerDto.BuyerPhone);
                var response = new APIBaseResponse(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("BuyerController", "BuyerRequestSMSCodeAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }
        }
        /// <summary>
        /// 使用者回傳驗證碼驗證是否驗證成功
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IHttpActionResult> BuyerRequestCodeVerificationAsync(BuyerRequestCodeDto buyerRequestCodeDto)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _buyerService.BuyerRequestCodeVerificationAsync(buyerRequestCodeDto.BuyerId, buyerRequestCodeDto.BuyerPhone, buyerRequestCodeDto.SMSCode);
                var response = new APIBaseResponse(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("BuyerController", "BuyerRequestSMSCodeAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }
        }
    }
}