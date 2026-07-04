using GymManagment.DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Formats.Tar;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WebApp_MVC01.Models;

namespace GymManagment.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntitiy , new() // it must be a table and parameterless constructor
    {
        // GetById
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);

        // Add
        //Task<int>
        void AddAsync(TEntity entity);

        // Update
        //Task<int> 
        void UpdateAsync(TEntity entity);

        // Delete
        //Task<int>
        void DeleteAsync(TEntity entity);

        // GetAll
        Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false, CancellationToken ct = default);

        // Check phone and email
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate , CancellationToken ct = default);

        // Check if member has plan or not
        Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate , bool tracking = false , CancellationToken ct = default );
    }
}
