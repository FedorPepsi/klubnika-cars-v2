namespace KlubnikaCars;

public interface IIdentifiable
{
    string Id { get; }
}

public interface IRepository<T> where T : IIdentifiable
{
    IReadOnlyList<T> All();
    T Get(string id);
    void Save(T item);
    void Remove(string id);
}

public class MemoryRepository<T> : IRepository<T> where T : IIdentifiable
{
    private readonly Dictionary<string, T> items = new();

    public IReadOnlyList<T> All() => items.Values.ToList();

    public T Get(string id)
    {
        if (!items.TryGetValue(id, out var item))
            throw new NotFoundError($"Объект {id} не найден.");
        return item;
    }

    public void Save(T item) => items[item.Id] = item;

    public void Remove(string id)
    {
        if (!items.Remove(id)) throw new NotFoundError($"Объект {id} не найден.");
    }
}
