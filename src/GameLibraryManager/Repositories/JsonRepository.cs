using System.Text.Json;
using GameLibraryManager.Exceptions;

namespace GameLibraryManager.Repositories;

public class JsonRepository<T> : IRepository<T> where T : class
{
    private readonly string _filePath;
    private readonly List<T> _items;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public JsonRepository(string filePath)
    {
        _filePath = filePath;
        _items = LoadFromFile();
    }

    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();

    public T? GetById(Guid id)
    {
        var prop = typeof(T).GetProperty("Id");
        if (prop is null) return null;
        return _items.FirstOrDefault(x => (Guid)prop.GetValue(x)! == id);
    }

    public void Add(T entity)
    {
        _items.Add(entity);
        SaveToFile();
    }

    public void Update(T entity)
    {
        var idProp = typeof(T).GetProperty("Id")!;
        var id = (Guid)idProp.GetValue(entity)!;
        var index = _items.FindIndex(x => (Guid)idProp.GetValue(x)! == id);
        if (index < 0)
            throw new EntityNotFoundException(typeof(T).Name, id);

        _items[index] = entity;
        SaveToFile();
    }

    public void Delete(Guid id)
    {
        var idProp = typeof(T).GetProperty("Id")!;
        var index = _items.FindIndex(x => (Guid)idProp.GetValue(x)! == id);
        if (index < 0)
            throw new EntityNotFoundException(typeof(T).Name, id);

        _items.RemoveAt(index);
        SaveToFile();
    }

    private List<T> LoadFromFile()
    {
        if (!File.Exists(_filePath)) return new List<T>();
        try
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<T>>(json, _options)
                   ?? new List<T>();
        }
        catch (JsonException ex)
        {
            throw new AppException($"Corrupt data file '{_filePath}'.", ex);
        }
    }

    private void SaveToFile()
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

        var json = JsonSerializer.Serialize(_items, _options);
        File.WriteAllText(_filePath, json);
    }
}
