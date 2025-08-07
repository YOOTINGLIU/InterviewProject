using ApplicationCore.Entities;
using ApplicationCore.Enum;
using ApplicationCore.Extensions;
using ApplicationCore.Interfaces;
using BidApi.Models;
using BidApi.Models.StoreProduct.StoreProductDTO;
using BidApi.ViewModel;
using BidApi.ViewModel.Product;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace BidApi.Services
{
    public class ProductService
    {
        private readonly IRepository<tb_Product> _productRepo;
        private readonly IRepository<tb_BidProduct> _bidProductRepo;
        private readonly IUnitOfWork _unitOfWork;
        private Common common;


        public ProductService(IRepository<tb_Product> productRepo, IRepository<tb_BidProduct> bidProductRepo, IUnitOfWork unitOfWork)
        {

            common = new Common();
            _productRepo = productRepo;
            _bidProductRepo = bidProductRepo;
            _unitOfWork = unitOfWork;
        }


        /// <summary>
        /// 取得商品詳細資料
        /// </summary>
        /// <param name="storeProductId">商品id</param>
        /// <returns></returns>
        public async Task<tb_Product> ProductGetAsync(int storeProductId)
        {
            try
            {
                var result = await _productRepo.GetByIdAsync(storeProductId);

                return result;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {

                    common.WriteLog("ProductService", "ProductGetAsync", $"ErrorMsg:innerErrorMessage  {ex.InnerException.Message}", true);
                }
                else
                {
                    common.WriteLog("ProductService", "ProductGetAsync", $"ErrorMsg:{ex.Message}", true);
                }

                ex = ex != null ? ex : new Exception("伺服器有誤，請重新操作");
                throw ex;
            }
        }

        /// <summary>
        /// 取的商品列表 
        /// </summary>
        /// <param name="productStatusDto">ProductStatus為是否上架 </param>
        /// <returns></returns>
        public async Task<List<tb_Product>> ProductListGetAsync(int shopId, bool productStatus, string search = null, int pages = 1)
        {
            try
            {
                var storeProductList = !productStatus
                ? await _productRepo.ListAsync(x => x.ShopId == shopId && !x.IsDel && x.ProductStatus == productStatus && x.BiddingStatus == (int)ProductBiddingStatusEnum.NotBidding)
                : await _productRepo.ListAsync(x => x.ShopId == shopId && !x.IsDel && x.ProductStatus == productStatus && (x.EndTime == null || x.EndTime >= DateTime.Now));


                return storeProductList.OrderByDescending(x => x.CreateDateTime).OrderByDescending(x => x.ProductNO).ToList();
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {

                    common.WriteLog("ProductService", "ProductListGetAsync", $"ErrorMsg:innerErrorMessage  {ex.InnerException.Message}", true);
                }
                else
                {
                    common.WriteLog("ProductService", "ProductListGetAsync", $"ErrorMsg:{ex.Message}", true);
                }
                ex = ex != null ? ex : new Exception("伺服器有誤，請重新操作");
                throw ex;
            }
        }
        /// <summary>
        /// 賣家取得競標結束產品列表
        /// </summary>
        /// <param name="shopId">商家ID</param>
        /// <returns></returns>
        public async Task<List<ProductOrderViewModel>> ProdctBidEndListGetAsync(int shopId, int pages = 1, string searchString = null)
        {
            try
            {

                var products = await _productRepo.ListAsync(x => x.ShopId == shopId && x.ProductStatus == true && x.EndTime < DateTime.Now && !x.IsDel);
                products = searchString == null
                    ? products
                    : products.FindAll(x => x.ProductName.Contains(searchString) || x.ProductLabel.Contains(searchString));
                var prodictOrderVMList = products.Select(p =>
               {
                   if (p.BiddingStatus == (int)ProductBiddingStatusEnum.Bidding)
                   {
                       var hasBidding = _bidProductRepo.Any(b => b.StoreProductId == p.StoreProductId);
                       _unitOfWork.BeginTransaction();
                       p.BiddingStatus = hasBidding ? (int)ProductBiddingStatusEnum.Winning : (int)ProductBiddingStatusEnum.Cancelled;
                       _unitOfWork.GetRepository<tb_Product>().Update(p);
                       _unitOfWork.Commit();
                   }
                   var reuslt = new ProductOrderViewModel()
                   {
                       StoreProductId = p.StoreProductId,
                       ProductName = p.ProductName,
                       ProductLabel = p.ProductLabel,
                       ProductNO = (int)p.ProductNO,
                       BiddingStatus = p.BiddingStatus,
                       IsAbandon = p.IsAbandon,
                       ImgUrl = p.ImgUrl,
                       EndTime = (DateTime)p.EndTime
                   };
                   return reuslt;
               }).OrderByDescending(p => p.EndTime).ToList();
                return prodictOrderVMList;
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductService", "ProdctBidEndListGetAsync", $"ErrorMsg:{ex.Message}", true);

                _unitOfWork.RollbackTransaction();
                ex = ex != null ? ex : new Exception("伺服器有誤，請重新操作");
                throw ex;
            }
        }
        /// <summary>
        /// 建立或編輯商品
        /// </summary>
        /// <param name="productDto">商品資料</param>
        /// <returns>建立成功或是編輯成功</returns>
        public async Task<tb_Product> ProductCreateOrEdintAsync(ProductDto productDto)
        {
            try
            {
                _unitOfWork.BeginTransaction();
                tb_Product result;

                if (productDto.StoreProductId == null)
                {
                    var newProduct = new tb_Product()
                    {
                        ShopId = productDto.ShopId,
                        ProductName = productDto?.ProductName ?? string.Empty,
                        ProductLabel = productDto?.ProductLabel ?? string.Empty,
                        BiddingTime = productDto?.BiddingTime ?? 0,
                        ReservePrice = productDto.ReservePrice,
                        PurchasePrice = productDto.PurchasePrice,
                        ImgUrl = productDto?.ImgUrl ?? string.Empty,
                        ProductStatus = false,
                        BiddingStatus = (int)ProductBiddingStatusEnum.NotBidding,
                        IsAbandon = (int)ProductIsAbandonEnum.Valid,
                        IsDel = false,
                        CreateDateTime = DateTime.Now
                    };

                    result = _unitOfWork.GetRepository<tb_Product>().Create(newProduct);
                }
                else
                {
                    var updateProduct = await _unitOfWork.GetRepository<tb_Product>().GetByIdAsync(productDto.StoreProductId);
                    updateProduct.ProductName = productDto.ProductName;
                    updateProduct.ProductLabel = productDto.ProductLabel;
                    updateProduct.BiddingTime = productDto.BiddingTime;
                    updateProduct.ReservePrice = productDto.ReservePrice;
                    updateProduct.PurchasePrice = productDto.PurchasePrice;
                    updateProduct.ImgUrl = updateProduct.ImgUrl == productDto.ImgUrl ? updateProduct.ImgUrl : productDto.ImgUrl;
                    result = _unitOfWork.GetRepository<tb_Product>().Update(updateProduct);

                }
                await _unitOfWork.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {

                _unitOfWork.RollbackTransaction();
                ex = ex != null ? ex : new Exception("伺服器有誤，請重新操作");
                throw ex;

            }
        }
        /// <summary>
        /// 刪除商品
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <returns></returns>
        public async Task<string> ProductDeleteAsync(int storeProductId)
        {
            try
            {
                string result = "刪除成功";
                _unitOfWork.BeginTransaction();
                var delProduct = await _unitOfWork.GetRepository<tb_Product>().FirstOrDefaultAsync(x => x.StoreProductId == storeProductId);
                if (delProduct == null) return result = "未建立商品";
                delProduct.IsDel = true;
                _unitOfWork.GetRepository<tb_Product>().Update(delProduct);
                await _unitOfWork.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductService", "ProductDeleteAsync", $"ErrorMsg:{ex.Message}", true);

                _unitOfWork.RollbackTransaction();
                throw new Exception("刪除失敗", ex);
            }

        }
        /// <summary>
        ///商品上下架
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <returns></returns>
        public async Task<string> ProductOnShelvesAsync(int storeProductId)
        {
            try
            {
                _unitOfWork.BeginTransaction();
                string result;
                var product = await _unitOfWork.GetRepository<tb_Product>().FirstOrDefaultAsync(x => x.StoreProductId == storeProductId);
                if (product.BiddingTime <= 0) throw new Exception("請設定競標時間");
                if (product.StartTime != null || product.EndTime != null) return result = "商品不可下架";
                product.ProductStatus = !product.ProductStatus;
                result = !product.ProductStatus ? "商品下架" : "商品上架";
                _unitOfWork.GetRepository<tb_Product>().Update(product);
                await _unitOfWork.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductService", "ProductOnShelvesAsync", $"ErrorMsg:{ex.Message}", true);

                _unitOfWork.RollbackTransaction();
                ex = ex != null ? ex : new Exception("伺服器錯誤請重新操作");
                throw ex;
            }
        }
        /// <summary>
        /// 商品開始競標
        /// </summary>
        /// <param name="storeProductId">競標商品id</param>
        /// <returns></returns>
        public async Task<string> ProductStartBiddingAsync(int storeProductId)
        {
            try
            {
                string result = "商品開始競標";
                _unitOfWork.BeginTransaction();
                var product = await _unitOfWork.GetRepository<tb_Product>().GetByIdAsync(storeProductId);
                if (!product.ProductStatus) throw new Exception("商品未上架");
                if (product.StartTime != null || product.EndTime != null) throw new Exception("上架錯誤");
                product.StartTime = DateTime.Now;
                product.EndTime = DateTime.Now.AddMinutes(product.BiddingTime);
                product.BiddingStatus = (int)ProductBiddingStatusEnum.Bidding;
                var todayStartTime = DateTime.Today.Date;
                var todayEndTime = DateTime.Today.Date.AddDays(1);
                var todyProdcutLsit = await _productRepo.ListAsync(x => x.ShopId == product.ShopId && x.StartTime >= todayStartTime && x.StartTime < todayEndTime && x.BiddingStatus > (int)ProductBiddingStatusEnum.NotBidding && !x.IsDel);//找到今天開始競標及結束競標的列表
                int count = todyProdcutLsit.Count;
                product.ProductNO = count + 1;
                _unitOfWork.GetRepository<tb_Product>().Update(product);
                await _unitOfWork.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductService", "ProductStartBiddingAsync", $"ErrorMsg:{ex.Message}", true);

                _unitOfWork.RollbackTransaction();
                ex = ex != null ? ex : new Exception("上架競標失敗,請重新操作");
                throw ex;
            }
        }
        /// <summary>
        /// 商品棄標
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <returns></returns>
        public async Task<tb_Product> ProductAbondonAsync(int storeProductId)
        {
            try
            {
                _unitOfWork.BeginTransaction();
                var product = await _unitOfWork.GetRepository<tb_Product>().GetByIdAsync(storeProductId);
                product.IsAbandon = product.IsAbandon == (int)ProductIsAbandonEnum.Valid ? (int)ProductIsAbandonEnum.Abandon : (int)ProductIsAbandonEnum.Valid;
                _unitOfWork.GetRepository<tb_Product>().Update(product);
                await _unitOfWork.CommitAsync();
                return product;
            }
            catch (Exception ex)
            {
                common.WriteLog("ProductService", "ProductAbondonAsync", $"ErrorMsg:{ex.Message}", true);

                _unitOfWork.RollbackTransaction();
                ex = ex != null ? ex : new Exception("伺服器有誤，請重新操作");
                throw ex;
            }
        }
        /// <summary>
        /// 商品排程將已經過期但未改狀態商品改狀態
        /// </summary>
        public async Task ProductChangeStatusSchedule()
        {
            try
            {
                var products = await _productRepo.ListAsync(p => p.BiddingStatus == (int)ProductBiddingStatusEnum.Bidding && p.EndTime < DateTime.Now);
                if (products.Count < 1) return;
                var storeProductIds = products.Select(p => p.StoreProductId);
                var biddingProducts = await _bidProductRepo.ListAsync(b => storeProductIds.Contains(b.StoreProductId));
                foreach (var p in products)
                {
                    if (storeProductIds.Contains(p.StoreProductId)) p.BiddingStatus = (int)ProductBiddingStatusEnum.Winning;
                    else p.BiddingStatus = (int)ProductBiddingStatusEnum.Cancelled;
                }
                _unitOfWork.BeginTransaction();
                _unitOfWork.GetRepository<tb_Product>().UpdateRange(products);
                _unitOfWork.Commit();
            }

            catch
            {
                _unitOfWork.RollbackTransaction();
            }

        }

    }
}