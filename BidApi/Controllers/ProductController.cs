using ApplicationCore.Entities;
using BidApi.Models;
using BidApi.Models.StoreProduct.StoreProductDTO;
using BidApi.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Threading.Tasks;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using HttpPostAttribute = System.Web.Mvc.HttpPostAttribute;

namespace BidApi.Controllers
{
    public class ProductController : ApiController
    {
        private readonly ProductService _productService;
        private Common common;

        public ProductController(ProductService productService)
        {
            _productService = productService;
            common = new Common();


        }

        //public ProductController()
        //{
        //}

        /// <summary>
        /// 取的商品詳細資料
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> ProductGetAsync(int storeProductId)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _productService.ProductGetAsync(storeProductId);
                var response = new APIBaseResponse(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductController", "ProductGetAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }
        }


        /// <summary>
        /// 建立或編輯商品
        /// </summary>
        /// <param name="bidProductDto"></param>
        /// <returns>建立成功或是編輯成功</returns>
        /// 
        [HttpPost]
        public async Task<IHttpActionResult> ProductCreateOrEdintAsync(ProductDto productDto)
        {
        
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _productService.ProductCreateOrEdintAsync(productDto);
                var response = new APIBaseResponse((int)APIStatus.Success, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductController", "ProductCreateOrEdintAsync", $"ErrorMsg:{ex.Message}", true);


                return Ok(new APIBaseResponse(ex.Message));
            }
        }



        /// <summary>
        /// 取得商品列表 
        /// </summary>
        /// <param name="productStatusDto">ProductStatus true||false 是否上架 </param>
        /// <returns></returns>
        /// 

        [HttpGet]
        public async Task<IHttpActionResult> ProductListGetAsync(int shopId, bool productStatus, string search = null, int pages = 1)
        {
            try
            {
              

                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _productService.ProductListGetAsync(shopId, productStatus, search, pages);
                var response = new APIBaseResponse(result);
                return Ok(response);
            }
            catch (Exception ex)
            {

                common.WriteLog("ProductController", "ProductListGetAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }

        }
        /// <summary>
        /// 取得競標結束產品列表
        /// </summary>
        /// <param name="shopId">商家ID</param>
        /// <returns>回傳已結束拍賣清單 VM</returns>
        /// 
        [HttpGet]
        public async Task<IHttpActionResult> ProdctBidEndGetListAsync(int shopId, int pages = 1)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _productService.ProdctBidEndListGetAsync(shopId, pages);
                var response = new APIBaseResponse(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductController", "ProdctBidEndGetListAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }
        }
        /// <summary>
        /// 商品上下架
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <returns></returns>
        /// 
        [HttpGet]
        public async Task<IHttpActionResult> ProductOnShelvesAsync(int storeProductId)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _productService.ProductOnShelvesAsync(storeProductId);
                var response = new APIBaseResponse((int)APIStatus.Success, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductController", "ProductOnShelvesAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }
        }
        /// <summary>
        /// 刪除商品
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> ProductDeleteAsync(int storeProductId)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _productService.ProductDeleteAsync(storeProductId);
                var response = new APIBaseResponse((int)APIStatus.Success, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductController", "ProductDeleteAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }
        }
        /// <summary>
        /// 商品開始競標
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> ProductStartBiddingAsync(int storeProductId)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _productService.ProductStartBiddingAsync(storeProductId);
                var response = new APIBaseResponse((int)APIStatus.Success, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductController", "ProductStartBiddingAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }
        }
        /// <summary>
        /// 商品是否棄標
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <returns>product更新後資料</returns>
        [HttpGet]
        public async Task<IHttpActionResult> ProductAbondonAsync(int storeProductId)
        {
            try
            {
                if (!ModelState.IsValid) return Ok(new APIBaseResponse("參數錯誤"));
                var result = await _productService.ProductAbondonAsync(storeProductId);
                var response = new APIBaseResponse((int)APIStatus.Success, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductController", "ProductAbondonAsync", $"ErrorMsg:{ex.Message}", true);

                return Ok(new APIBaseResponse(ex.Message));
            }
        }



    }
}
