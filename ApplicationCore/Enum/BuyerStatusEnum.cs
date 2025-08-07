using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Enum
{
    public enum BuyerStatusEnum
    {
        [Display(Name = "未驗證")] Unverified = 0,
        [Display(Name = "驗證完成")] Verified = 1,
    }
}
