using RealEstate.Core.Entities;
using RealEstate.DAL.Context;
using RealEstate.DAL.Repositories.Interfaces;

namespace RealEstate.DAL.Repositories.Implementations;

public sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = new();

    public IGenericRepository<T> Repository<T>() where T : BaseEntity
    {
        var type = typeof(T);
        if (_repositories.TryGetValue(type, out var repository))
        {
            return (IGenericRepository<T>)repository;
        }

        var created = new GenericRepository<T>(dbContext);
        _repositories[type] = created;
        return created;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => dbContext.SaveChangesAsync(cancellationToken);
}
