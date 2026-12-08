using System.Linq.Expressions;
using ResortApp.Application.Common.Interfaces;
using ResortApp.Domain.Entities;

namespace ResortApp.Test.Fakes;

internal class FakeRepository<T> : IRepository<T> where T : class
{
    public List<T> Items { get; } = [];
    public Exception? GetException { get; set; }
    public Exception? RemoveException { get; set; }

    public IEnumerable<T> GetAll(
        Expression<Func<T, bool>>? filter = null,
        string? includeProperties = null,
        bool tracked = false)
    {
        return filter is null ? Items.ToList() : Items.AsQueryable().Where(filter).ToList();
    }

    public T? Get(Expression<Func<T, bool>> filter, string? includeProperties = null, bool tracked = false)
    {
        if (GetException is not null)
        {
            throw GetException;
        }

        return Items.AsQueryable().FirstOrDefault(filter);
    }

    public void Add(T entity) => Items.Add(entity);

    public bool Any(Expression<Func<T, bool>>? filter)
    {
        return filter is null ? Items.Count != 0 : Items.AsQueryable().Any(filter);
    }

    public void Remove(T entity)
    {
        if (RemoveException is not null)
        {
            throw RemoveException;
        }

        Items.Remove(entity);
    }
}

internal sealed class FakeVillaRepository : FakeRepository<Villa>, IVillaRepository
{
    public void Update(Villa entity) { }
}

internal sealed class FakeVillaNumberRepository : FakeRepository<VillaNumber>, IVillaNumberRepository
{
    public void Update(VillaNumber entity) { }
}

internal sealed class FakeBookingRepository : FakeRepository<Booking>, IBookingRepository
{
    public void Update(Booking entity) { }
}

internal sealed class FakeApplicationUserRepository : FakeRepository<ApplicationUser>, IApplicationUserRepository
{
}

internal sealed class FakeAmenityRepository : FakeRepository<Amenity>, IAmenityRepository
{
    public void Update(Amenity entity) { }
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public FakeVillaRepository Villas { get; } = new();
    public FakeVillaNumberRepository VillaNumbers { get; } = new();
    public FakeBookingRepository Bookings { get; } = new();
    public FakeApplicationUserRepository Users { get; } = new();
    public FakeAmenityRepository Amenities { get; } = new();

    public IVillaRepository Villa => Villas;
    public IVillaNumberRepository VillaNumber => VillaNumbers;
    public IBookingRepository Booking => Bookings;
    public IApplicationUserRepository User => Users;
    public IAmenityRepository Amenity => Amenities;
    public int SaveCount { get; private set; }

    public void Save() => SaveCount++;
}
