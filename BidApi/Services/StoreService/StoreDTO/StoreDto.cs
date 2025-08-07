using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BidApi.Models.Store.StoreDTO
{
    public class CreateStoreDto
    {
        public long ShopId { get; set; }
        [StringLength(50)]

        public string ShopName { get; set; }


        public decimal MiniBid { get; set; }

        public int BidLimit { get; set; }

        [StringLength(100)]
        public string Notify { get; set; }

        [StringLength(100)]
        public string PaymentMethod { get; set; }

        public bool NoticeWinningBid { get; set; }

        public bool OverNoticeBid { get; set; }

        public int PaymentSettings { get; set; }

        [StringLength(50)]
        public string PayeeName { get; set; }

        [StringLength(50)]

        [RegularExpression(@"^09\d{8}$", ErrorMessage = "電話號碼格式輸入錯誤")]

        public string PayeePhone { get; set; }

        [StringLength(50)]
        public string BankName { get; set; }

        [StringLength(50)]
        public string BankAccount { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        public string StorePicUrl { get; set; }
        public byte[] StorePic { get; set; }
        public string OtherMark { get; set; }



    }
}