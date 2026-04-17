namespace CPMv0.Repository;

public class Repository<T> 
{
    private List<T> _items = new List<T>();

    public void Add(T entity)
    {
        _items.Add(entity);
    }

    public void Delete(T entity)
    {
        _items.Remove(entity);
    }
    
    public T GetById(Predicate<T> predicate)
    {
        return _items.FirstOrDefault(p => predicate(p));
    }

    public List<T> GetAll()
    { 
        return _items;
    }
}