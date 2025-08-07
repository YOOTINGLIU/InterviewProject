using ApplicationCore.Entities;
using ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class BidRepositoryWithTransaction<TEntity> : BidRepository<TEntity>, IRepository<TEntity> where TEntity : BaseEntity
    {
        public BidRepositoryWithTransaction(BidContext dbContext) : base(dbContext)
        {
        }
        public override sealed TEntity Create(TEntity entity)
        {

            DbContext.Set<TEntity>().Add(entity);
            return entity;
        }

        public override sealed TEntity Update(TEntity entity)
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
            return entity;
        }

        [Obsolete]
        public override sealed TEntity Delete(TEntity entity)
        {
            return entity;
        }

        public override sealed IEnumerable<TEntity> AddRange(IEnumerable<TEntity> entities)
        {
            DbContext.Set<TEntity>().AddRange(entities);
            return entities;
        }

        public override sealed IEnumerable<TEntity> UpdateRange(IEnumerable<TEntity> entities)
        {
            var primaryKeyProperty = typeof(TEntity).GetProperty(GetPrimaryKeyPropertyName<TEntity>());
            //var entityList = entities.ToList();

            foreach (var entity in entities)
            {
                var primaryKeyValue = primaryKeyProperty.GetValue(entity);
                var existingEntity = DbContext.Set<TEntity>().Find(primaryKeyValue);

                // 更新現有實體的屬性值
                foreach (var property in typeof(TEntity).GetProperties())
                {
                    if (property != primaryKeyProperty)
                    {
                        property.SetValue(existingEntity, property.GetValue(entity));
                    }
                }
            }

            return entities;
        }

        [Obsolete]

        public override sealed IEnumerable<TEntity> DeleteRange(IEnumerable<TEntity> entities)
        {
            return entities;
        }

        [Obsolete]
        public override sealed async Task<TEntity> AddAsync(TEntity entity)
        {
            throw new NotImplementedException();
        }

        [Obsolete]
        public override sealed async Task<TEntity> UpdateAsync(TEntity entity)
        {
            throw new NotImplementedException();
        }

        [Obsolete]
        public override sealed async Task<TEntity> DeleteAsync(TEntity entity)
        {
            throw new NotImplementedException();
        }

        [Obsolete]
        public override sealed async Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities)
        {
            throw new NotImplementedException();
        }

        [Obsolete]
        public override sealed async Task<IEnumerable<TEntity>> UpdateRangeAsync(IEnumerable<TEntity> entities)
        {
            throw new NotImplementedException();
        }

        [Obsolete]
        public override sealed async Task<IEnumerable<TEntity>> DeleteRangeAsync(IEnumerable<TEntity> entities)
        {
            throw new NotImplementedException();
        }
       

       


    }
}
