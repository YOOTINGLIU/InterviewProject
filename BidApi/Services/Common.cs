using Microsoft.Security.Application;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace BidApi.Services
{

    //Html.AntiXssRaw 擴充方法
    public static class HtmlHelperExtensions
    {
        public static MvcHtmlString AntiXssRaw(this HtmlHelper html, string rawHtml) =>
            MvcHtmlString.Create(Sanitizer.GetSafeHtmlFragment(rawHtml));
    }

    public enum httpGetPost
    {
        Post,
        Get
    }
    public class Common
    {
   
        /// <summary>
        /// DataTable Convert 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <returns></returns>
        public List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        public T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                    {
                        object value = dr[column.ColumnName];
                        if (value == DBNull.Value)
                        { value = null; }

                        PropertyInfo property = temp.GetProperty(column.ColumnName, BindingFlags.Instance | BindingFlags.IgnoreCase | BindingFlags.Public);

                        if (property != null && property.CanWrite)
                        { property.SetValue(obj, value, null); }
                    }

                    else
                        continue;
                }
            }
            return obj;
        }


      
        /// <summary>
        /// 寫log 用
        /// </summary>
        /// <param name="type">例如:gamebar 專用 就填 Gamebar 會產生資料夾</param>
        /// <param name="FunctionNameFolder">例如:Gamebar 內的 AllPay 專用 就填 AllPay 會產生資料夾</param>
        /// <param name="content">log 內文</param>
        /// <param name="boolwritelog"> 是否開啟寫LOG </param>
        public void WriteLog(string type, string FunctionNameFolder, string content, bool boolwritelog)
        {

            //檢查為空值則return
            type = folderrule(type);
            if (string.IsNullOrEmpty(type))
            { return; }
            //檢查為空值則return
            FunctionNameFolder = folderrule(FunctionNameFolder);
            if (string.IsNullOrEmpty(FunctionNameFolder))
            { return; }

            string FileDirectoryPath = ConfigurationManager.AppSettings["LogPath"] + HttpContext.Current.Request.ServerVariables["HTTP_HOST"].ToString().Split(':')[0] + @"\" + type + @"\" + FunctionNameFolder;
            FileDirectoryPath += @"\" + DateTime.Now.ToString("yyyyMM"); // 以月份 分類 建立

            //new Class.Pub.Mail().SendDevelopDebugErrMail(Class.Config.Config.WebSiteENName, FileDirectoryPath, HttpContext.Current.Server.MachineName, System.Net.Mail.MailPriority.Normal);

            DirectoryInfo di = new DirectoryInfo(FileDirectoryPath);

            if (boolwritelog == true)
            {
                if (!di.Exists) di.Create();
                Random rd = new Random(Guid.NewGuid().GetHashCode());//案加上亂數 避免同一時間點 檔案lock住
                string fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + rd.Next(0, 9999) + ".log";
                File.WriteAllText(FileDirectoryPath + "/" + fileName, content);
            }
        }

        public string folderrule(string foldername)
        {
            //移除資料夾不允許符號 \/:*?"<>|
            foldername = foldername.Replace("\\", "").Replace("/", "").Replace(":", "").Replace("*", "").Replace("?", "").Replace("\"", "").Replace("<", "").Replace(">", "").Replace("|", "");
            return foldername;
        }



        // / 轉半形的函數(DBC case)
        // /
        // /任一字元串
        // /半形字元串
        // /
        // /全形空格為12288，半形空格為32
        // /其他字元半形(33-126)與全形(65281-65374)的對應關係是：均相差65248
        // /
        public String ToDBC(String input)
        {
            char[] c = input.ToCharArray();
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i] == 12288)
                {
                    c[i] = (char)32;
                    continue;
                }
                if (c[i] > 65280 && c[i] < 65375)
                    c[i] = (char)(c[i] - 65248);
            }
            return new String(c);
        }
 

        //AES加密
        public string AesEncrypt(string EnString, string Key, string IV)
        {
            string szResult;
            byte[] byResult;

            AesCryptoServiceProvider aes = new AesCryptoServiceProvider();
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = Encoding.ASCII.GetBytes(Key);
            aes.IV = Encoding.ASCII.GetBytes(IV);

            using (MemoryStream memoryStream = new MemoryStream())
            {
                ICryptoTransform cryptoTransform = aes.CreateEncryptor();

                using (CryptoStream encStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write))
                {
                    UTF8Encoding oUTF8 = new UTF8Encoding(false);

                    using (StreamWriter streamWriter = new StreamWriter(encStream, oUTF8))
                    {
                        streamWriter.Write(EnString);
                        streamWriter.Close();
                    }
                    encStream.Close();
                }
                byResult = memoryStream.ToArray();
                memoryStream.Close();
            }

            szResult = Convert.ToBase64String(byResult);

            return szResult;
        }

        //AES解密
        public string AesDecrypt(string DeString, string Key, string IV)
        {
            string szResult;
            byte[] encryptedBytes = Convert.FromBase64String(DeString);

            AesCryptoServiceProvider aes = new AesCryptoServiceProvider();

            aes.Key = Encoding.UTF8.GetBytes(Key);
            aes.IV = Encoding.UTF8.GetBytes(IV);

            using (MemoryStream memoryStream = new MemoryStream(encryptedBytes))
            {
                ICryptoTransform cryptoTransform = aes.CreateDecryptor();

                using (CryptoStream encStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Read))
                {
                    UTF8Encoding oUTF8 = new UTF8Encoding(false);

                    using (StreamReader streamReader = new StreamReader(encStream, oUTF8))
                    {
                        szResult = streamReader.ReadToEnd();

                        streamReader.Close();
                    }
                    encStream.Close();
                }
                memoryStream.Close();
            }

            int nPadding = Convert.ToInt32(szResult[szResult.Length - 1]);
            // Remove padding character for PHP.
            if (nPadding.Equals(4))
            {
                szResult = szResult.Substring(0, szResult.Length - nPadding);
            }

            return szResult;
        }

        /// <summary>
        ///  生成訂單編碼,20位，日期部分在二次隨機數
        /// </summary>
        /// <returns></returns>
        public string CreateOrderNo()
        {
            var strNo = DateTime.Now.ToString("yyMMddHHmmssms");
            var iSeed = CreateRandSeed();
            var iSeed2 = NextRandom(1000, 2);
            iSeed = iSeed - 500 + iSeed2;
            var rnd = new Random(iSeed);
            var strExt = rnd.Next(1000, 10000);
            strNo += strExt;

            //再拼接2位
            //rnd = new Random(iSeed - 1);
            //strExt = rnd.Next(10, 99);
            //strNo += strExt;
            return strNo;
        }

        public int CreateRandSeed()
        {
            var iSeed = 0;
            var guid = Guid.NewGuid().ToString();
            iSeed = guid.GetHashCode();
            return iSeed;
        }

        public int NextRandom(int numSeeds, int length)
        {
            // Create a byte array to hold the random value.    
            byte[] randomNumber = new byte[length];
            // Create a new instance of the RNGCryptoServiceProvider.    
            System.Security.Cryptography.RNGCryptoServiceProvider rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
            // Fill the array with a random value.    
            rng.GetBytes(randomNumber);
            // Convert the byte to an uint value to make the modulus operation easier.    
            uint randomResult = 0x0;
            for (int i = 0; i < length; i++)
            {
                randomResult |= ((uint)randomNumber[i] << ((length - 1 - i) * 8));
            }
            return (int)(randomResult % numSeeds) + 1;
        }

        #region DoWebRequest
        //WebRequest function 
        public static void doWebRequest(string url, string var, httpGetPost GetOrPost, ref string result)
        {
            try
            {
                //懶人url 幫他自動+http
                url = (url.Substring(0, 7) == "http://" || url.Substring(0, 8) == "https://") ? url : "http://" + url;
                HttpWebRequest request = HttpWebRequest.Create(url) as HttpWebRequest;

                //######Ricky 20140722 加入 Proxy ByPass 程式端寫法  以省去 webconfig 日益累積的 url Begin
                Uri myUri = new Uri(url);
                string host = myUri.Host;
                string httpDomain = "";
                if (url.IndexOf("https://") > -1)
                { httpDomain = "https://" + host; }
                else
                { httpDomain = "http://" + host; }

                //若是指定IP則方式如下
                string[] strByPass = new string[] { httpDomain };

                //request.Proxy = new WebProxy(new Uri("http://10.30.7.29:80"), true, strByPass);
                request.Proxy = new WebProxy(new Uri("http://10.20.2.10:80"), true, strByPass);
                request.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;
                //######Ricky 20140722 加入 Proxy ByPass 程式端寫法  以省去 webconfig 日益累積的 url End


                if (GetOrPost == httpGetPost.Post)
                {
                    request.Method = "POST";
                    //方法
                    request.KeepAlive = true;
                    //是否保持連線
                    request.ContentType = "application/x-www-form-urlencoded";

                    string param = var;
                    //byte[] bs = Encoding.ASCII.GetBytes(param);
                    byte[] bs = System.Text.Encoding.UTF8.GetBytes(param);

                    using (Stream reqStream = request.GetRequestStream())
                    {
                        reqStream.Write(bs, 0, bs.Length);
                    }
                }

                if (GetOrPost == httpGetPost.Get)
                {
                    request.Method = "Get";
                }

                using (WebResponse response = request.GetResponse())
                {
                    StreamReader sr = new StreamReader(response.GetResponseStream());
                    result = sr.ReadToEnd();

                    if (string.IsNullOrEmpty(result))
                    {
                        result = "";
                    }
                    sr.Close();
                }
            }
            catch (WebException Wex)//(Exception ex)
            {
                //加一下LOG 檔案 (測試OK註解)      
                //測試OK 後註解掉 避免檔案太多照成負擔 
                //============== 加LOG查看 ============================  
                //string txt = "Now is :" + DateTime.Now.ToString() + Environment.NewLine;
                //txt += "WebException：" + Wex.ToString() + Environment.NewLine;
                //new Common().WriteLog("WebRequest", "WebRequest", txt, true);
                //============== 加LOG查看 ============================
                using (var stream = Wex.Response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    result = Wex.Message;
                    result += "WebException內容:" + reader.ReadToEnd();
                }
                //new Class.Pub.Mail().SendDevelopDebugErrMail(Class.Config.Config.WebSiteENName, result, new HttpApplication().Server.MachineName, System.Net.Mail.MailPriority.Normal);
                //result = Wex.ToString();
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
        }
        #endregion

        #region 檢查時間搓是否在時限內

        //檢查時間搓是否在時限內
        public bool CheckTStamp(long time)
        {
            if (time > (ConvertDateTimeIntUct() + 1200) || time < (ConvertDateTimeIntUct() - 1200))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 轉換為Unix時間戳記
        /// </summary>
        /// <param name="time">現在時間</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static long ConvertDateTimeInt(DateTime time)
        {
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            return Convert.ToInt64((time - startTime).TotalSeconds);
        }

        /// <summary>
        /// 轉換為Unix Uct時間戳記
        /// </summary>
        /// <param name="time">現在時間</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static long ConvertDateTimeIntUct()
        {
            return ((int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds);
        }

        #endregion

        /// <summary>
        /// 文字過瀘
        /// </summary>
        /// <param name="replaceStr"></param>
        /// <returns></returns>
        public string SafeHtmlReplace(string replaceStr)
        {
            replaceStr = replaceStr.Replace("\n", "********");
            replaceStr = MvcHtmlString.Create(Sanitizer.GetSafeHtmlFragment(replaceStr)).ToString();
            replaceStr = replaceStr.Replace("********", "\n");

            return replaceStr;
        }
    }
}