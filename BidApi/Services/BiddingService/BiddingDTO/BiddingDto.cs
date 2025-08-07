using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BidApi.Services.BiddingService.BiddingDTO
{
    public class BiddingDto
    {
        [Required(ErrorMessage = "必填")]
        public string BuyerId { get; set; }
        public long StoreProductId { get; set; }
        [Required(ErrorMessage = "必填")]
        
        public decimal AddBiddingPrice { get; set; }
        public bool IsPurchase { get; set; }
    }
}