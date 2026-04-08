using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RealEstate.Core.Entities;
using RealEstate.DAL.Context;
using RealEstate.DAL.Repositories.Interfaces;

namespace RealEstate.DAL.Repositories.Implementations;

public sealed class GenericRepository<T>(AppDbContext dbContext) : IGenericRepository<T> where T : BaseEntity
{
    private readonly DbSet<T> _dbSet = dbContext.Set<T>();

    public IQueryable<T> Query() => _dbSet.AsQueryable();

    public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _dbSet.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        => _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);

    public Task AddAsync(T entity, CancellationToken cancellationToken = default)
        => _dbSet.AddAsync(entity, cancellationToken).AsTask();

    public void Update(T entity) => _dbSet.Update(entity);

    public void Remove(T entity) => _dbSet.Remove(entity);
}
