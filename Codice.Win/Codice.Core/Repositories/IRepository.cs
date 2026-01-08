namespace Codice.Core.Repositories;

public interface IRepository<T>
{
    IEnumerable<T> GetAll();
    T? GetById(int id);
    T Add(T entity);
    void Update(T entity);
    void Delete(int id);
}
