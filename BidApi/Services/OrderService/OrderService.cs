using ApplicationCore.Entities;
using ApplicationCore.Extensions;
using ApplicationCore.Interfaces;
using BidApi.ViewModel.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace BidApi.Services.OrderService
{

    public class OrderService
    {
        private readonly IRepository<tb_Product> _productRepo;
        private readonly IRepository<tb_Order> _orderRepo;
        private readonly IRepository<tb_BidProduct> _bidProductRepo;
        private readonly IRepository<tb_Buyer> _buyerRepo;
        private readonly IRepository<tb_Store> _storeRepo;
        private readonly IUnitOfWork _unitOfWork;
        private Common common;


        public OrderService(IRepository<tb_Product> productRepo, IRepository<tb_Order> orderRepo, IRepository<tb_BidProduct> bidProductRepo, IRepository<tb_Buyer> buyerRepo, IRepository<tb_Store> storeRepo, IUnitOfWork unitOfWork)
        {
            _productRepo = productRepo;
            _orderRepo = orderRepo;
            _bidProductRepo = bidProductRepo;
            _buyerRepo = buyerRepo;
            _storeRepo = storeRepo;
            _unitOfWork = unitOfWork;
            common = new Common();

        }

        /// <summary>
        /// 買家訂單列表
        /// </summary>
        /// <param name="buyerId">買家ID</param>
        /// <param name="searchDate">搜尋日期</param>
        /// <returns></returns>
        public async Task<List<BuyerOrderViewModel>> BuyerOrderListGetAsync(string buyerId, int pages = 1, DateTime? searchDate = null)
        {
            try
            {
                DateTime startDate = new DateTime();
                DateTime endDate = new DateTime();
                if (searchDate.HasValue)
                {
                    startDate = searchDate.Value.Date;
                    endDate = searchDate.Value.Date.AddDays(1);
                }
                var orders = searchDate.HasValue //根據填入日期查詢
                    ? await _orderRepo.ListAsync(o => startDate <= o.CreateDateTime && o.CreateDateTime < endDate && o.BuyerId == buyerId)
                    : await _orderRepo.ListAsync(o => o.BuyerId == buyerId);
                var ordersStoreProductId = orders.Select(order => order.StoreProductId);
                var products = _productRepo.Where(product => ordersStoreProductId.Contains(product.StoreProductId) && product.EndTime < DateTime.Now).OrderByDescending(p => p.EndTime).ToList();//找出與訂單符合且已經結束拍賣的商品清單再根據結束日期排序
                var buyerOrderViewModels = products.Select(p =>
                {
                    var result = new BuyerOrderViewModel()
                    {
                        OrderId = orders.FirstOrDefault(o => o.StoreProductId == p.StoreProductId).OrderId,
                        ProductName = p.ProductName,
                        StoreProductId = p.StoreProductId,
                        Date = orders.FirstOrDefault(o => o.StoreProductId == p.StoreProductId).CreateDateTime,
                        ShopId = p.ShopId
                        
                    };
                    return result;

                }).ToList();


                return buyerOrderViewModels;
            }
            catch (Exception ex)
            {
                common.WriteLog("OrderService", "BuyerOrderListGetAsync", $"ErrorMsg:{ex.Message}", true);

                ex = ex != null ? ex : new Exception("伺服器發生錯誤，請重新操作", ex);
                throw ex;
            }
        }

        /// <summary>
        /// 訂單詳細資料
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <returns></returns>
        public async Task<OrderDetailViewModel> OrderDetailGetAsync(int storeProductId)
        {
            try
            {
                var product = await _productRepo.GetByIdAsync(storeProductId);
                var order = await _orderRepo.FirstOrDefaultAsync(o => o.StoreProductId == storeProductId);
                var buyer = order != null ? await _buyerRepo.GetByIdAsync(order.BuyerId) : null;
                var store = product != null ? await _storeRepo.GetByIdAsync(product.ShopId) : null;
                var orderDetailVM = new OrderDetailViewModel()
                {
                    OrderDetail = order,
                    BuyerDetail = buyer,
                    ProductDetail = product,
                    StoreDetail = store,

                };
                return orderDetailVM;
            }
            catch (Exception ex)
            {
                common.WriteLog("OrderService", "OrderDetailGetAsync", $"ErrorMsg:{ex.Message}", true);

                ex = ex != null ? ex : new Exception("伺服器發生錯誤，請重新操作");
                throw ex;
            }
        }
    }
}