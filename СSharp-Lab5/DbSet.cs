using System.Collections;
using СSharp_Lab5.Entities;
using СSharp_Lab5.Enums;

namespace СSharp_Lab5;

public class DbSet<T> : IEnumerable<T> where T : Entity
{
    private readonly List<T> _data;

    public DbSet()
    {
        _data = new List<T>();
    }

    public void Load(List<T> entities)
    {
        _data.Clear();
        _data.AddRange(entities);
    }


    public void Add(T entity)
    {
        if (_data.Contains(entity))
            throw new InvalidOperationException("Сущность уже существует в DbSet.");

        entity.State = EntityState.Added;
        _data.Add(entity);
    }

    public void Remove(T entity)
    {
        entity.State = EntityState.Deleted;
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _data.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}