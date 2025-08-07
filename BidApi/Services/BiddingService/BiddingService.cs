using ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using BidApi.Services.BiddingService.BiddingDTO;
using ApplicationCore.Interfaces;
using BidApi.ViewModel.Bidding;
using ApplicationCore.Enum;

namespace BidApi.Services.BiddingService
{
    public class BiddingService
    {
        private readonly IRepository<tb_Product> _productRepo;
        private readonly IRepository<tb_Order> _orderRepo;
        private readonly IRepository<tb_BidProduct> _bidProductRepo;
        private readonly IRepository<tb_Buyer> _buyerRepo;
        private readonly IUnitOfWork _unitOfWork;
        private Common common;


        public BiddingService(IRepository<tb_Product> productRepo, IRepository<tb_Order> orderRepo, IRepository<tb_BidProduct> bidProductRepo, IRepository<tb_Buyer> buyerRepo, IUnitOfWork unitOfWork)
        {
            _productRepo = productRepo;
            _orderRepo = orderRepo;
            _bidProductRepo = bidProductRepo;
            _buyerRepo = buyerRepo;
            _unitOfWork = unitOfWork;
            common = new Common();

        }
        /// <summary>
        /// 競標
        /// </summary>
        /// <param name="biddingDto"></param>
        /// <returns>最後一位出價者姓名及價錢</returns>
        public async Task<List<BidderInfo>> BiddingProductAsync(BiddingDto biddingDto)
        {
            try
            {
                _unitOfWork.BeginTransaction();
                var product = await _productRepo.GetByIdAsync(biddingDto.StoreProductId);
                var bidProductList = await _unitOfWork.GetRepository<tb_BidProduct>().ListAsync(x => x.StoreProductId == biddingDto.StoreProductId);
                if (product.EndTime <= DateTime.Now) throw new Exception("競標時間已經結束");
                var lastBidder = bidProductList.Count > 0 ? bidProductList.Last() : null;//找出最後一個競標者 或沒有
                if (lastBidder != null && lastBidder.BuyerId == biddingDto.BuyerId) throw new Exception("請勿重複出價"); //出價者與最後出價同一人就返回
                var bidProduct = new tb_BidProduct()//加入競標
                {
                    BiddingPrice = biddingDto.AddBiddingPrice,
                    StoreProductId = biddingDto.StoreProductId,
                    BuyerId = biddingDto.BuyerId,
                    LastPrice = bidProductList.Count < 1 ? product.ReservePrice + biddingDto.AddBiddingPrice : lastBidder.LastPrice + biddingDto.AddBiddingPrice,//將出價與上一次最後價格相加 
                    CreateDateTime = DateTime.Now
                };
                var order = bidProductList.Count < 1 ? new tb_Order() : await _unitOfWork.GetRepository<tb_Order>().FirstOrDefaultAsync(o => o.StoreProductId == biddingDto.StoreProductId);//看是否為第一個競標 如果是 產出新的order 否 去找到舊的
                order.StoreProductId = biddingDto.StoreProductId;
                order.BuyerId = biddingDto.BuyerId;
                order.FinalBidPrice = bidProduct.LastPrice;
                order.CreateDateTime = DateTime.Now;
                if (biddingDto.IsPurchase)//如果是直購
                {
                    product.EndTime = DateTime.Now;
                    product.BiddingStatus = (int)ProductBiddingStatusEnum.Winning;
                    bidProduct.BiddingPrice = biddingDto.AddBiddingPrice;
                    bidProduct.LastPrice = (decimal)product.PurchasePrice;
                    order.FinalBidPrice = (decimal)product.PurchasePrice;
                }
                if (bidProductList.Count < 1) _unitOfWork.GetRepository<tb_Order>().Create(order);
                else _unitOfWork.GetRepository<tb_Order>().Update(order);
                _unitOfWork.GetRepository<tb_BidProduct>().Create(bidProduct);
                _unitOfWork.GetRepository<tb_Product>().Update(product);
                await _unitOfWork.CommitAsync();
                bidProductList.Add(bidProduct);
                var bidderInfoList=await GetBidderInfoList(bidProductList);
               // var lastBidderInfo = bidderInfoList.FirstOrDefault();
                return bidderInfoList;
            }
            catch (Exception ex)
            {
                _unitOfWork.RollbackTransaction();
                common.WriteLog("BiddingService", "BiddingProductAsync", $"ErrorMsg:{ex.Message}", true);

                ex = ex != null ? ex : new Exception("伺服器發生錯誤，請重新操作", ex);
                throw ex;
            }
        }

        /// <summary>
        /// 取得競標資料 包含出價者姓名 順序從大到小
        /// </summary>
        /// <param name="storeProductId">商品ID</param>
        /// <returns></returns> 
        public async Task<List<BidderInfo>> GetBidderInfoListAsync(int storeProductId)
        {
            try
            {
                var bidProductList = await _bidProductRepo.ListAsync(x => x.StoreProductId == storeProductId);
                var result= await GetBidderInfoList(bidProductList);
                return result;
            }
            catch (Exception ex)
            {
                common.WriteLog("BiddingService", "GetBidderInfoListAsync", $"ErrorMsg:{ex.Message}", true);

                ex = ex != null ? ex : new Exception("伺服器發生錯誤，請重新操作", ex);
                throw ex;
            }
        }
        /// <summary>
        /// 取得競標資料 含人名 最後出價排序從大到小
        /// </summary>
        /// <param name="bidProductList">商品出價列表</param>
        /// <returns></returns>
        private async Task<List<BidderInfo>> GetBidderInfoList(List<tb_BidProduct> bidProductList)
        {
            try
            {

            var bidProductBuyersId = bidProductList.Select(b => b.BuyerId);
            var buyers = await _buyerRepo.ListAsync(b => bidProductBuyersId.Contains(b.BuyerId));
            var bidderInfoList = bidProductList.Select(bidder =>
            {
                var result = new BidderInfo()
                {
                    BidId = bidder.BidId,
                    BuyerId = bidder.BuyerId,
                    BuyerName = buyers.FirstOrDefault(buyer => buyer.BuyerId == bidder.BuyerId).BuyerName,
                    StoreProductId = bidder.StoreProductId,
                    BiddingPrice = bidder.BiddingPrice,
                    LastPrice = bidder.LastPrice,
                    CreateDateTime = bidder.CreateDateTime
                };
                return result;
            }).OrderByDescending(b => b.CreateDateTime).ToList();
            return bidderInfoList;
            }
            catch(Exception ex)
            {
                common.WriteLog("BiddingService", "GetBidderInfoList", $"ErrorMsg:{ex.Message}", true);
                throw ex;
            }
        }
    }
}