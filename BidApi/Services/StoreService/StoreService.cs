using ApplicationCore.Entities;
using ApplicationCore.Extensions;
using ApplicationCore.Interfaces;
using BidApi.Models;
using BidApi.Models.Store.StoreDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace BidApi.Services
{
    public class StoreService
    {
        private readonly IRepository<tb_Store> _storeRepo;
        private readonly IUnitOfWork _unitOfWork;
        private Common common;


        public StoreService(IRepository<tb_Store> storeRepo, IUnitOfWork unitOfWork)
        {
            _storeRepo = storeRepo;
            _unitOfWork = unitOfWork;
            common = new Common();

        }
        /// <summary>
        /// 新增商家資料 若已經有了則更新商家資料
        /// </summary>
        /// <param name="storeData">店家完整資料 必須有shopId</param>
        /// <returns>更新資訊</returns>
        public async Task<tb_Store> StoreDataCreateOrUpdateAsync(CreateStoreDto storeDto)
        {
            try
            {
                var result = new tb_Store();
                _unitOfWork.BeginTransaction();
                var hasStore = await _unitOfWork.GetRepository<tb_Store>().AnyAsync(x => x.ShopId == storeDto.ShopId);
             
                if (!hasStore)
                {
                    var newStoreData = new tb_Store()
                    {
                        ShopId = storeDto.ShopId,
                        ShopName=storeDto.ShopName,
                        MiniBid = storeDto.MiniBid,
                        BidLimit = storeDto.BidLimit,
                        Notify = storeDto.Notify,
                        PaymentMethod = storeDto.PaymentMethod,
                        NoticeWinningBid = storeDto.NoticeWinningBid,
                        OverNoticeBid = storeDto.OverNoticeBid,
                        PaymentSettings = storeDto.PaymentSettings,
                        PayeeName = storeDto.PayeeName,
                        PayeePhone = storeDto.PayeePhone,
                        BankName = storeDto.BankName,
                        BankAccount = storeDto.BankAccount,
                        Address = storeDto.Address,
                        StorePic = storeDto?.StorePicUrl??string.Empty,
                        OtherMark = storeDto.OtherMark,
                        CreateDateTime = DateTime.Now
                    };
                    result = _unitOfWork.GetRepository<tb_Store>().Create(newStoreData);
                }
                else
                {
                    var updateStoreData = await _storeRepo.GetByIdAsync(storeDto.ShopId);
                    updateStoreData.MiniBid = storeDto.MiniBid;
                    updateStoreData.BidLimit = storeDto.BidLimit;
                    updateStoreData.Notify = storeDto.Notify;
                    updateStoreData.PaymentMethod = storeDto.PaymentMethod;
                    updateStoreData.NoticeWinningBid = storeDto.NoticeWinningBid;
                    updateStoreData.OverNoticeBid = storeDto.OverNoticeBid;
                    updateStoreData.PaymentSettings = storeDto.PaymentSettings;
                    updateStoreData.PayeeName = storeDto.PayeeName;
                    updateStoreData.PayeePhone = storeDto.PayeePhone;
                    updateStoreData.BankName = storeDto.BankName;
                    updateStoreData.BankAccount = storeDto.BankAccount;
                    updateStoreData.Address = storeDto.Address;
                    updateStoreData.StorePic = updateStoreData.StorePic == storeDto.StorePicUrl ? updateStoreData.StorePic : storeDto.StorePicUrl;
                    updateStoreData.UpdateTime = DateTime.Now;
                    updateStoreData.OtherMark = storeDto.OtherMark;
                    result = _unitOfWork.GetRepository<tb_Store>().Update(updateStoreData);
                }
                await _unitOfWork.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                common.WriteLog("StoreService", "StoreDataCreateOrUpdateAsync", $"ErrorMsg:{ex.Message}", true);

                _unitOfWork.RollbackTransaction();
                                ex = ex != null ? ex : new Exception("伺服器有誤，請重新操作");
                throw ex;
            }
        }
        /// <summary>
        /// 檢查商家資料是否填齊全 
        /// </summary>
        /// <returns>回傳true 或是 false</returns>
        public async Task<bool> StoreDataCheckAsync(int shopId)
        {
            try
            {
                bool result = false;
                var storedata = await _storeRepo.FirstOrDefaultAsync(x => x.ShopId == shopId);
                if (storedata == null) return result;
                bool payeeName = storedata.PayeeName == null ? false : true;
                bool paymentMethod = storedata.PaymentMethod == null ? false : true;
                bool payeePhone = storedata.PayeePhone == null ? false : true;
                bool bankNameAndAccount = true;
                if (storedata.PaymentSettings == 1)
                {
                    bankNameAndAccount = storedata.BankName == null ? false : true;
                    bankNameAndAccount = storedata.BankAccount == null ? false : true;
                }
                if (payeeName && paymentMethod && payeePhone && bankNameAndAccount) result = true;
                return result;
            }
            catch (Exception ex)
            {
                common.WriteLog("StoreService", "StoreDataCheckAsync", $"ErrorMsg:{ex.Message}", true);

                ex = ex != null ? ex : new Exception("伺服器有誤，請重新操作");
                throw ex;
            }
        }
        /// <summary>
        /// 取得商家資料 如果沒有給他一個空白的表
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<tb_Store> StoreDataGetAsync(int shopId)
        {
            try
            {
                var result = await _storeRepo.GetByIdAsync(shopId);
                if (result == null)
                {
                    result = new tb_Store()
                    {
                        ShopId = shopId,
                        ShopName=string.Empty,
                        MiniBid = 10,
                        BidLimit = 20,
                        Notify = "手機簡訊",
                        PaymentMethod = "截圖私訊粉絲團",
                        NoticeWinningBid = false,
                        OverNoticeBid = false,
                        PaymentSettings = 1,
                        PayeeName = string.Empty,
                        PayeePhone = string.Empty,
                        BankName = string.Empty,
                        BankAccount = string.Empty,
                        Address = string.Empty,
                        StorePic = string.Empty,
                        OtherMark = string.Empty,
                        CreateDateTime = DateTime.Now,
                    };
                }
                return result;
            }
            catch (Exception ex)
            {
                common.WriteLog("StoreService", "StoreDataGetAsync", $"ErrorMsg:{ex.Message}", true);

                ex = ex != null ? ex : new Exception("伺服器有誤，請重新操作");
                throw ex;
              
            }
        }
    }
}