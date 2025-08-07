using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BidApi.Services.BuyerService.BuyerDto
{/// <summary>
/// 買家請求簡訊驗證碼
/// </summary>
    public class BuyerRequestSMSCodeDto
    {
        public string BuyerId { set; get; }
        [RegularExpression(@"^09\d{8}$", ErrorMessage = "電話號碼格式輸入錯誤")]
        public string BuyerPhone { set; get; }

    }
    /// <summary>
    /// 買家驗證
    /// </summary>
    public class BuyerRequestCodeDto
    {
        public string BuyerId { set; get; }
        [RegularExpression(@"^09\d{8}$", ErrorMessage = "電話號碼格式輸入錯誤")]
        public string BuyerPhone { set; get; }
        [RegularExpression(@"^[0-9]{7}$", ErrorMessage = "驗證碼格式錯誤")]
        public string SMSCode { set; get; }


    }
    public class BuyerLoginDto
    {
        public string BuyerId { set; get; }
        public string BuyerName { set; get; }
    }

}