using ApplicationCore.Entities;
using ApplicationCore.Enum;
using ApplicationCore.Interfaces;
using BidApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace BidApi.Services.BuyerService
{
    public class BuyerService
    {
        private readonly IRepository<tb_Buyer> _buyerRepo;
        private readonly IRepository<tb_SMSBuyerAuthData> _SMSBuyerAuthDataRepo;
        private readonly IRepository<tb_SMSBuyerAuthSendlog> _SMSBuyerAuthSendlogRepo;
        private readonly IUnitOfWork _unitOfWork;
        private Common common;


        public BuyerService(IRepository<tb_Buyer> buyerRepo, IRepository<tb_SMSBuyerAuthData> sMSBuyerAuthDataRepo, IRepository<tb_SMSBuyerAuthSendlog> sMSBuyerAuthSendlogRepo, IUnitOfWork unitOfWork)
        {
            _buyerRepo = buyerRepo;
            _SMSBuyerAuthDataRepo = sMSBuyerAuthDataRepo;
            _SMSBuyerAuthSendlogRepo = sMSBuyerAuthSendlogRepo;
            _unitOfWork = unitOfWork;
            common = new Common();

        }


        /// <summary>
        /// 買家登入
        /// </summary>
        /// <param name="buyerId"></param>
        /// <param name="buyerName"></param>
        /// <returns></returns>
        public async Task<string> BuyerLoginAsync(string buyerId, string buyerName)
        {
            try
            {
                var hasBuyer = await _buyerRepo.AnyAsync(b => b.BuyerId == buyerId);
                new Common().WriteLog("BuyerService", "BuyerLogin參數檢查", $"buyerId:{buyerId},buyerName:{buyerName},hasBuyer:{hasBuyer}", true);
                if (!hasBuyer)
                {
                    _unitOfWork.BeginTransaction();

                    var newBuyer = new tb_Buyer()
                    {
                        BuyerId = buyerId,
                        BuyerName = buyerName,
                        BuyerPhone = string.Empty,
                        BuyerStatus = (int)BuyerStatusEnum.Unverified,
                        CreateDateTime = DateTime.Now,
                        LastLoginDateTime = DateTime.Now
                    };
                    _unitOfWork.GetRepository<tb_Buyer>().Create(newBuyer);
                    await _unitOfWork.CommitAsync();
                }
                //else
                //{

                //    _unitOfWork.BeginTransaction();
                //    new Common().WriteLog("BuyerService", "BuyerLogin檢查", $"_unitOfWork:{_unitOfWork is null}", true);
                //    var buyer = await _buyerRepo.FirstOrDefaultAsync(b => b.BuyerId == buyerId);
                //    buyer.LastLoginDateTime = DateTime.Now;
                //    _unitOfWork.GetRepository<tb_Buyer>().Update(buyer);
                //    await _unitOfWork.CommitAsync();
                //}

                return "登入成功";
            }
            catch (Exception ex)
            {
                _unitOfWork.RollbackTransaction();
                ex = ex != null ? ex : new Exception("登入失敗");
                common.WriteLog("BuyerService", "BuyerLoginAsync", $"ErrorMsg:{ex.Message}", true);

                throw ex;
            }
        }
        /// <summary>
        /// 檢查買家是否通過驗證
        /// </summary>
        /// <param name="buyerId"></param>
        /// <returns></returns>
        public async Task<bool> BuyerCheckVerifyAsync(string buyerId)
        {
            try
            {
                bool result = true;
                var buyer = await _buyerRepo.FirstOrDefaultAsync(b => b.BuyerId == buyerId)??null;
                if (buyer is null ||buyer.BuyerStatus != (int)BuyerStatusEnum.Verified ) result = false;
                return result;
            }
            catch (Exception ex)
            {
                common.WriteLog("BuyerService", "BuyerCheckVerifyAsync", $"ErrorMsg:{ex.Message}", true);
                ex = ex ?? new Exception("伺服器有誤 請重新操作");
                throw ex;
            }
        }
        /// <summary>
        /// 買家請求簡訊驗證碼
        /// </summary>
        /// <param name="buyerId"></param>
        /// <param name="buyerPhone"></param>
        /// <returns></returns>
        public async Task<bool> BuyerRequestSMSCodeAsync(string buyerId, string buyerPhone)
        {
            try
            {
                _unitOfWork.BeginTransaction();
                var buyer = await _buyerRepo.FirstOrDefaultAsync(b => b.BuyerId == buyerId);
                buyer.BuyerPhone = buyerPhone;
                Random random = new Random();
                int authCode = random.Next(1000000, 10000000);
                var buyerAuthData = new tb_SMSBuyerAuthData()
                {
                    BuyerId = buyerId,
                    AuthStatus = (int)BuyerStatusEnum.Unverified,
                    AuthCode = authCode.ToString(),
                    CreateDateTime = DateTime.Now,
                    ExpireDateTime = DateTime.Now.AddMinutes(1)
                };
                var buyerAuthSendLog = new tb_SMSBuyerAuthSendlog()
                {
                    BuyerId = buyerId,
                    BuyerPhone = buyerPhone,
                    SMSMsg = $"【直播導購王】會員註冊，驗證碼為 {authCode}，請勿提供給他人註冊，以防您的門號被用於詐欺。",
                    CreateDateTime = DateTime.Now
                };
               
                _unitOfWork.GetRepository<tb_Buyer>().Update(buyer);
                _unitOfWork.GetRepository<tb_SMSBuyerAuthData>().Create(buyerAuthData);
                _unitOfWork.GetRepository<tb_SMSBuyerAuthSendlog>().Create(buyerAuthSendLog);
                var smsResponse = SingleReportApiResponse.SingleApi(buyerAuthSendLog.BuyerPhone, buyerAuthSendLog.SMSMsg);
                if (smsResponse.StaTusCode != 1) throw new Exception("電信有誤，發送失敗");
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                common.WriteLog("BuyerService", "BuyerRequestSMSCodeAsync", $"ErrorMsg:{ex.Message}", true);

                ex = ex ?? new Exception("伺服器有誤 請重新操作");
                throw ex;
            }
        }
        /// <summary>
        /// 使用者回傳驗證碼驗證是否驗證成功
        /// </summary> 
        /// <param name="buyerId"></param>
        /// <param name="buyerPhone"></param>
        /// <param name="SMSCode"></param>
        /// <returns></returns>
        public async Task<bool> BuyerRequestCodeVerificationAsync(string buyerId, string buyerPhone, string SMSCode)
        {
            try
            {
                var SMSBuyerAuthDatas = await _SMSBuyerAuthDataRepo.ListAsync(s => s.BuyerId == buyerId && s.ExpireDateTime > DateTime.Now);
                if (SMSBuyerAuthDatas.Count < 1) return false;
                SMSBuyerAuthDatas.ForEach(s =>
                {
                    if (s.AuthCode == SMSCode) s.AuthStatus = (int)BuyerStatusEnum.Verified;
                });
                var authStatus = SMSBuyerAuthDatas.Any(s => s.AuthStatus == (int)BuyerStatusEnum.Verified);
                var buyer = await _buyerRepo.FirstOrDefaultAsync(b => b.BuyerId == buyerId && b.BuyerPhone == buyerPhone);
                if (authStatus) buyer.BuyerStatus = (int)BuyerStatusEnum.Verified;
                else return false;
                _unitOfWork.BeginTransaction();
                _unitOfWork.GetRepository<tb_SMSBuyerAuthData>().UpdateRange(SMSBuyerAuthDatas);
                _unitOfWork.GetRepository<tb_Buyer>().Update(buyer);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                common.WriteLog("BuyerService", "BuyerRequestCodeVerificationAsync", $"ErrorMsg:{ex.Message}", true);
                ex = ex ?? new Exception("伺服器有誤 請重新操作");
                throw ex;
            }
        }
    }
}