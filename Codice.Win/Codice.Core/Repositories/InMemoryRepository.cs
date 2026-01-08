using System.Collections.Concurrent;

namespace Codice.Core.Repositories;

public class InMemoryRepository<T> : IRepository<T> where T : class
{
    private readonly ConcurrentDictionary<int, T> _store = new();
    private int _nextId = 1;
    private readonly Action<T, int>? _setId;
    private readonly Func<T, int>? _getId;

    public InMemoryRepository(Func<T, int>? getId = null, Action<T, int>? setId = null)
    {
        _getId = getId;
        _setId = setId;
    }

    public IEnumerable<T> GetAll() => _store.Values;

    public T? GetById(int id) => _store.TryGetValue(id, out var val) ? val : null;

    public T Add(T entity)
    {
        var id = _nextId++;
        _setId?.Invoke(entity, id);
        _store[id] = entity;
        return entity;
    }

    public void Update(T entity)
    {
        if (_getId == null) throw new InvalidOperationException("getId no configurado.");
        var id = _getId(entity);
        if (!_store.ContainsKey(id)) throw new KeyNotFoundException("No existe el id.");
        _store[id] = entity;
    }

    public void Delete(int id)
    {
        _store.TryRemove(id, out _);
    }
}
