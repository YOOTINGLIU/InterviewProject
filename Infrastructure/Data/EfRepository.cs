using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ApplicationCore.Entities;
using ApplicationCore.Interfaces;

namespace Infrastructure.Data
{
    public class BidRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity

    {
        protected readonly BidContext DbContext;

        public BidRepository(BidContext dbContext)
        {
            DbContext = dbContext;
        }

        public virtual async Task<TEntity> AddAsync(TEntity entity)
        {
            DbContext.Set<TEntity>().Add(entity);
            await DbContext.SaveChangesAsync();
            return entity;
        }

        public virtual IEnumerable<TEntity> AddRange(IEnumerable<TEntity> entities)
        {
            throw new NotImplementedException();
        }

        public virtual async Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities)
        {
            DbContext.Set<TEntity>().AddRange(entities);
            await DbContext.SaveChangesAsync();
            return entities;
        }

        public virtual bool Any(Expression<Func<TEntity, bool>> expression)
        {
            return  DbContext.Set<TEntity>().Any(expression);
        }

        public virtual async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression)
        {
            return await DbContext.Set<TEntity>().AnyAsync(expression);

        }

        public virtual TEntity Create(TEntity entity)
        {
            DbContext.Set<TEntity>().Add(entity);
            DbContext.SaveChanges();
            return entity;
        }

        public virtual TEntity Delete(TEntity instance)
        {
            throw new NotImplementedException();
        }

        public virtual Task<TEntity> DeleteAsync(TEntity entity)
        {
            throw new NotImplementedException();
        }

        public virtual IEnumerable<TEntity> DeleteRange(IEnumerable<TEntity> entities)
        {
            throw new NotImplementedException();
        }

        public virtual Task<IEnumerable<TEntity>> DeleteRangeAsync(IEnumerable<TEntity> entities)
        {
            throw new NotImplementedException();
        }

        public virtual TEntity FirstOrDefault(Expression<Func<TEntity, bool>> expression)
        {
            return DbContext.Set<TEntity>().FirstOrDefault(expression);
        }

        public virtual async Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> expression)
        {
            return await DbContext.Set<TEntity>().FirstOrDefaultAsync(expression);

        } 
        public virtual TEntity LastOrDefault(Expression<Func<TEntity, bool>> expression)
        {
            return  DbContext.Set<TEntity>().LastOrDefault(expression);
        }

        public virtual TEntity GetById<TId>(TId Id)
        {
            throw new NotImplementedException();
        }

        public virtual async Task<TEntity> GetByIdAsync<TId>(TId id)
        {
            return await DbContext.Set<TEntity>().FindAsync(id);
        }

        public virtual List<TEntity> List(Expression<Func<TEntity, bool>> expression)
        {
            return  DbContext.Set<TEntity>().Where(expression).AsNoTracking().ToList();

        }

        public virtual async Task<List<TEntity>> ListAsync()
        {
            return await ListAsync(x => true);

        }

        public virtual async Task<List<TEntity>> ListAsync(Expression<Func<TEntity, bool>> expression)
        {
            return await DbContext.Set<TEntity>().Where(expression).AsNoTracking().ToListAsync();
        }

        public virtual TEntity SingleOrDefault(Expression<Func<TEntity, bool>> expression)
        {
            throw new NotImplementedException();
        }

        public virtual Task<TEntity> SingleOrDefaultAsync(Expression<Func<TEntity, bool>> expression)
        {
            throw new NotImplementedException();
        }

        public virtual TEntity Update(TEntity entity)
        {

            throw new NotImplementedException();
        }

        public virtual async Task<TEntity> UpdateAsync(TEntity entity)
        {
            var pKName = GetPrimaryKeyPropertyName<TEntity>();
            PropertyInfo pKProperty = typeof(TEntity).GetProperty(pKName);
            var pKValue = pKProperty.GetValue(entity);
            var existingEntity = DbContext.Set<TEntity>().Find(pKValue);

            // 複製屬性值到現有的實體
            foreach (var property in typeof(TEntity).GetProperties())
            {
                if (property.Name != pKName)
                {
                    property.SetValue(existingEntity, property.GetValue(entity));
                }
            }
            await DbContext.SaveChangesAsync();
            return existingEntity;
        }

        public virtual IEnumerable<TEntity> UpdateRange(IEnumerable<TEntity> entities)
        {
            throw new NotImplementedException();
        }
       

        public virtual Task<IEnumerable<TEntity>> UpdateRangeAsync(IEnumerable<TEntity> entities)
        {
            throw new NotImplementedException();
        }
        [Obsolete]

        public virtual IEnumerable<TEntity> Where(Expression<Func<TEntity, bool>> expression)
        {
            return DbContext.Set<TEntity>().Where(expression);
        }

        /// <summary>
        /// 傳回pk name
        /// </summary>
        /// <typeparam name="T">資料庫class</typeparam>
        /// <returns>回傳table pkname 或是 null</returns>
        protected string GetPrimaryKeyPropertyName<T>()
        {
            PropertyInfo[] properties = typeof(T).GetProperties();

            foreach (var property in properties)
            {
                var attributes = property.GetCustomAttributes(typeof(KeyAttribute), true);
                if (attributes.Length > 0)
                {
                    return property.Name;
                }
            }

            return null;
        }
    }
}
