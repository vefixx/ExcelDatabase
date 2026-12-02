using System.Collections;
using СSharp_Lab5.Entities;

namespace СSharp_Lab5;

public class DbSet<T> : IEnumerable<T> where T : Entity
{
    private readonly List<T> _data;

    public DbSet()
    {
        _data = new List<T>();
    }


    public void Add(T entity)
    {
        _data.Add(entity);
    }

    public void AddRange(List<T> entities)
    {
        foreach (T entity in entities)
        {
            _data.Add(entity);
        }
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