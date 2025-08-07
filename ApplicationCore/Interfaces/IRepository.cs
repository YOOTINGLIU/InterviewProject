using ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Interfaces
{
	public interface IRepository<TEntity> where TEntity : BaseEntity
		//通用型Repository Repository(與資料庫連接)
		//實作在EfRepository
	{
		/// <summary>
		/// 建立一個Entity。
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		TEntity Create(TEntity instance);

		/// <summary>
		/// 更新一個Entity。
		/// </summary>
		/// <param name="instance"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		TEntity Update(TEntity instance);

		/// <summary>
		/// 軟刪除一個Entity。
		/// </summary>
		/// <param name="instance"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		TEntity Delete(TEntity instance);

		/// <summary>
		/// 給定條件尋找是否存在
		/// </summary>
		/// <param name="expression"></param>
		/// <returns></returns>
		bool Any(Expression<Func<TEntity, bool>> expression);

		/// <summary>
		/// 給定ID尋找對應之Entity
		/// </summary>
		/// <typeparam name="TId"></typeparam>
		/// <param name="Id"></param>
		/// <returns></returns>
		TEntity GetById<TId>(TId Id);

		/// <summary>
		/// 給定條件篩選出Entity並.ToList()
		/// </summary>
		/// <param name="expression"></param>
		/// <returns></returns>
		List<TEntity> List(Expression<Func<TEntity, bool>> expression);

		/// <summary>
		/// 給定條件尋找第一筆符合的Entity，若無則回傳預設值（多為null）
		/// </summary>
		/// <param name="expression"></param>
		/// <returns></returns>
		TEntity FirstOrDefault(Expression<Func<TEntity, bool>> expression);

		/// <summary>
		/// 給定條件尋找唯一符合的Entity，若非唯一則回傳預設值（多為null）
		/// </summary>
		/// <param name="expression"></param>
		/// <returns></returns>
		TEntity SingleOrDefault(Expression<Func<TEntity, bool>> expression);

		/// <summary>
		/// 給定條件尋找複數個符合條件的Entity
		/// </summary>
		/// <param name="expression"></param>
		/// <returns></returns>
		IEnumerable<TEntity> Where(Expression<Func<TEntity, bool>> expression);

		/// <summary>
		/// 建立多個Entity。
		/// </summary>
		/// <param name="entities"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		IEnumerable<TEntity> AddRange(IEnumerable<TEntity> entities);

		/// <summary>
		/// 更新多個Entity。
		/// </summary>
		/// <param name="entities"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		IEnumerable<TEntity> UpdateRange(IEnumerable<TEntity> entities);

		/// <summary>
		/// 軟刪除多個Entity。
		/// </summary>
		/// <param name="entities"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		IEnumerable<TEntity> DeleteRange(IEnumerable<TEntity> entities);

		/// <summary>
		/// 非同步建立一個Entity。
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		Task<TEntity> AddAsync(TEntity entity);

		/// <summary>
		/// 非同步更新一個Entity。
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		Task<TEntity> UpdateAsync(TEntity entity);

		/// <summary>
		/// 非同步軟刪除一個Entity。
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		Task<TEntity> DeleteAsync(TEntity entity);

		/// <summary>
		/// 非同步建立多個Entity。
		/// </summary>
		/// <param name="entities"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities);

		/// <summary>
		/// 非同步更新多個Entity。
		/// </summary>
		/// <param name="entities"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		Task<IEnumerable<TEntity>> UpdateRangeAsync(IEnumerable<TEntity> entities);

		/// <summary>
		/// 非同步軟刪除多個Entity。
		/// </summary>
		/// <param name="entities"></param>
		/// <param name="shouldSaveChanges"></param>
		/// <returns></returns>
		Task<IEnumerable<TEntity>> DeleteRangeAsync(IEnumerable<TEntity> entities);

		/// <summary>
		/// 給定ID非同步尋找對應之Entity
		/// </summary>
		/// <typeparam name="TId"></typeparam>
		/// <param name="id"></param>
		/// <returns></returns>
		Task<TEntity> GetByIdAsync<TId>(TId id);

		/// <summary>
		/// 給定條件非同步尋找第一筆符合的Entity，若無則回傳預設值（多為null）
		/// </summary>
		/// <param name="expression"></param>
		/// <returns></returns>
		Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> expression);
		/// <summary>
		/// 給定條件非同步尋找最後一筆符合的Entity，若無則回傳預設值（多為null）
		/// </summary>
		/// <param name="expression"></param>
		/// <returns></returns>
		TEntity LastOrDefault(Expression<Func<TEntity, bool>> expression);

		/// <summary>
		/// 給定條件非同步尋找唯一符合的Entity，若非唯一則回傳預設值（多為null）
		/// </summary>
		/// <param name="expression"></param>
		/// <returns></returns>
		Task<TEntity> SingleOrDefaultAsync(Expression<Func<TEntity, bool>> expression);

		/// <summary>
		/// 給定條件非同步尋找是否存在
		/// </summary>
		/// <param name="expression"></param>
		/// <returns></returns>
		Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression);

		/// <summary>
		/// 非同步撈出所有未被刪除的Entity並.ToList()
		/// </summary>
		/// <returns></returns>
		Task<List<TEntity>> ListAsync();

		/// <summary>
		/// 給定條件非同步篩選出Entity並.ToList()
		/// </summary>
		/// <param name="expression"></param>
		/// <returns></returns>
		Task<List<TEntity>> ListAsync(Expression<Func<TEntity, bool>> expression);

		///// <summary>
		///// SaveChanges儲存變更。若CUD相關的Repository方法將shouldSaveChanges設為false，則需呼叫本方法以儲存變更至資料庫。
		///// </summary>
		//void Commit();

		///// <summary>
		///// SaveChanges非同步儲存變更。若CUD相關的Repository方法將shouldSaveChanges設為false，則需呼叫本方法以儲存變更至資料庫。
		///// </summary>
		///// <returns></returns>
		//Task CommitAsync();
	}

}
