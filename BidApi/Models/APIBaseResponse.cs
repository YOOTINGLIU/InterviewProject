using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BidApi.Models
{
    public class APIBaseResponse
    {
        public APIBaseResponse(int apiStatus,object response)
        {
            Status = apiStatus;
            ErrorMessage = string.Empty;
            Response = response;
        }

        public APIBaseResponse(object response )
        {
            Status = (int)APIStatus.Success;
            ErrorMessage = string.Empty;
            Response = response;
        }
        public APIBaseResponse(string errorMessage)
        {
            Status = (int)APIStatus.Fail;
            ErrorMessage = errorMessage;
        }

        public APIBaseResponse()
        {
        }

        public int Status { get; set; }
        public string ErrorMessage { get; set; }
        public object Response { get; set; }
    }

    public enum APIStatus
    {
        [Display(Name = "失敗")] Fail = 0,
        [Display(Name = "成功")] Success = 1,

    }
}