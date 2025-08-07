using ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BidApi.ViewModel.Order
{
    public class OrderDetailViewModel
    {
        public tb_Order OrderDetail { get; set; }
        public tb_Buyer BuyerDetail { get; set; }
        public tb_Product ProductDetail { get; set; }
        public tb_Store StoreDetail { get; set; }
    }
}