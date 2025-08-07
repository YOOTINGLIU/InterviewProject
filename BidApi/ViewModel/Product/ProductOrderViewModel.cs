using ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BidApi.ViewModel.Product
{
    /// <summary>
    /// 已結束清單單一目錄
    /// </summary>
    public class ProductOrderViewModel
    {
        public long StoreProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductLabel { get; set; }
        public int ProductNO { get; set; }
        public string ImgUrl { get; set; }
        public int BiddingStatus { get; set; }
        public int IsAbandon { get; set; }
        public DateTime EndTime { get; set; }
    }


}