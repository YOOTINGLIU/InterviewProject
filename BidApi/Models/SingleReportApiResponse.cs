using BidApi.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

namespace BidApi.Models
{
    public class SingleReportApiResponse
    {
        public int StaTusCode { get; set; }
        public object Result { get; set; }

        /// <summary>
        /// 單筆簡訊發送
        /// </summary>
        /// <param name="destination">手機門號(國外門號請+國碼)</param>
        /// <param name="smsBody">簡訊內容</param>
        /// <param name="smsType">簡訊類型</param>
        public static SingleReportApiResponse SingleApi(/*string MsgFrom,*/ string destination, string smsBody, String smsType = "OTP")
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string Token = "2c0351b1-156d-4076-b125-c272c28430b7";
            Token = string.Format("{0}:{1}", Token, (int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds);
            Token = Convert.ToBase64String((Encoding.UTF8).GetBytes(Token ?? string.Empty));
            //抓config  沒有則走預設
            //if (DateTime.Now >= new DateTime(2022, 07, 01, 0, 0, 0)) // 7/1開始區分
            //{
            //    if (ConfigurationManager.AppSettings[MsgFrom] != null)
            //    {
            //        Token = ConfigurationManager.AppSettings[MsgFrom].ToString();
            //    }
            //}
            var api = "https://api.omgms.com.tw/api/sms/Single";
            var nv = new NameValueCollection();

            nv.Add("Destination", destination);
            nv.Add("SmsBody", smsBody);
            nv.Add("SmsType", smsType);

            //using (var client = new WebClient())
            //{
            //    client.Encoding = Encoding.UTF8;

            //    client.Headers.Add("Auth", Token);
            //    return client.UploadValues(api, nv)
            //                 .GetString()
            //                 .DeserializeObject<SingleReportApiResponse>();
            //}

            new Common().WriteLog("BuyerRequestSMSCodeAsync", "BuyerRequestSMS", "123", true);
            using (var client = new WebClient())
            {
                client.Encoding = Encoding.UTF8;
                client.Headers.Add("Auth", Token);
                byte[] responseBytes = client.UploadValues(api, nv);
                string response = Encoding.UTF8.GetString(responseBytes);
                return JsonConvert.DeserializeObject<SingleReportApiResponse>(response);
            }
        }

    }


}