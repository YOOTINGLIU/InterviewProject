using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Enum
{
    public enum ProductBiddingStatusEnum
    {
        [Display(Name = "未競標")] NotBidding = 0,
        [Display(Name = "競標中")] Bidding = 1,
        [Display(Name = "得標")] Winning = 2,
        [Display(Name = "流標")] Cancelled = 3,

    }
}
