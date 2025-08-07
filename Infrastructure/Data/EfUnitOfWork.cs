using ApplicationCore.Entities;
using ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class EfUnitOfWork : IUnitOfWork
    {
        protected readonly BidContext DbContext;

        private bool _disposed;
        private Dictionary<Type,object> _repositories; // Hashtable和Dictionary類似，都是key-value對

        public EfUnitOfWork(BidContext dbContext)
        {
            DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        /// <summary>
        /// 開始交易
        /// </summary>
        public void BeginTransaction()
        {
            DbContext.Database.BeginTransaction();
        }
        /// <summary>
        /// 將改變儲存至資料庫
        /// </summary>
        public void Commit()
        {
            DbContext.Database.CurrentTransaction.Commit();
            DbContext.SaveChanges();
        }
        /// <summary>
        /// 將改變非同步儲存至資料庫
        /// </summary>
       
        public async Task CommitAsync()
        {
            DbContext.Database.CurrentTransaction.Commit();
            await DbContext.SaveChangesAsync();
        }

        public void Dispose()
        {
            if (!_disposed)
                DbContext.Dispose();
            _disposed = true;
        }
        /// <summary>
        /// 取得給定型別的Repository（型別：EfRepositoryWithTransaction<T>）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public IRepository<T> GetRepository<T>() where T : BaseEntity
        {
            if (_repositories == null)
            {
                _repositories = new Dictionary<Type, object>();
            }

            var type = typeof(T);
            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(BidRepositoryWithTransaction<>);
                var repositoryInstance =
                    Activator.CreateInstance(repositoryType.MakeGenericType(typeof(T)), DbContext)
                    ?? throw new ArgumentNullException(typeof(BidRepositoryWithTransaction<>).Name);

                _repositories.Add(type, repositoryInstance);
            }
            return (IRepository<T>)_repositories[type];
        }
        /// <summary>
        /// 滾回交易
        /// </summary>
        public void RollbackTransaction()
        {
            DbContext.Database.CurrentTransaction.Rollback();
        }
    }
}
