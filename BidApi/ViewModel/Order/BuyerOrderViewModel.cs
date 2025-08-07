using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BidApi.ViewModel.Order
{
    public class BuyerOrderViewModel
    {
        public long OrderId { get; set; }
        public long StoreProductId { get; set; }
        public string ProductName { get; set; }
        public DateTime Date { get; set; }
        public long ShopId  { get; set;}
}
}