using ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BidApi.ViewModel.Bidding
{
  
    public class BidderInfo
    {
        public long BidId { get; set; }
        public string BuyerId { get; set; }
        public string BuyerName { get; set; }
        public long StoreProductId { get; set; }
        public decimal BiddingPrice { get; set; }
        public decimal LastPrice { get; set; }
        public DateTime CreateDateTime { get; set; }

    }
}