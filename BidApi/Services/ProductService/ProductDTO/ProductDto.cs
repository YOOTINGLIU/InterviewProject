using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BidApi.Models.StoreProduct.StoreProductDTO
{/// <summary>
/// 
/// </summary>
    public class ProductDto
    {
        public long? StoreProductId { get; set; }
        [Required(ErrorMessage = "必填")]
        public long ShopId { get; set; }
        public string ProductName { get; set; }
        public string ProductLabel { get; set; }
        public int BiddingTime { get; set; }
        public decimal ReservePrice { get; set; }
        public decimal? PurchasePrice { get; set; }
        public string ImgUrl { get; set; }
        // [FromForm(Name = "Img")]
        public byte[] Img { get; set; }
    }
    public class ProductStatusDto
    {
        public int ShopId { get; set; }
        public bool ProductStatus { get; set; }
        public string Search { get; set; } = null;
        public int Pages { get; set; } = 1;
    }
}