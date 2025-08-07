using ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Interfaces
{
	public interface IUnitOfWork : IDisposable
	{
		//針對交易、CUD
		void BeginTransaction(); //開始交易
		void RollbackTransaction();//TRY-CATCH
		void Commit();
		Task CommitAsync(); //非同步的存入
		IRepository<T> GetRepository<T>() where T : BaseEntity;//裡面的CUD都沒有存取
	}
}
