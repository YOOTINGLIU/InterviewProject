using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Enum
{
    public enum ProductIsAbandonEnum
    {
        [Display(Name = "未棄標")] Valid = 0,
        [Display(Name = "棄標")] Abandon = 1,
    }
}
