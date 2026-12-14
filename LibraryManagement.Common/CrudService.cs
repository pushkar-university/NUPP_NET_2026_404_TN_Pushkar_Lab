using System.Text.Json;
namespace LibraryManagement.Common;
public interface ICrudService<T> { void Create(T element); T Read(Guid id); IEnumerable<T> ReadAll(); void Update(T element); void Remove(T element); }
// Delegate
public delegate void CreatedHandler<T>(T element);
public class CrudService<T> : ICrudService<T> where T:IEntity {
 private Dictionary<Guid,T> items = new();
 // Event
 public event CreatedHandler<T> Created;
 public void Create(T element) { items.Add(element.Id,element); Created?.Invoke(element); }
 public T Read(Guid id)=>items[id]; public IEnumerable<T> ReadAll()=>items.Values.ToArray();
 public void Update(T element) { if(!items.ContainsKey(element.Id)) throw new KeyNotFoundException(); items[element.Id]=element; }
 public void Remove(T element)=>items.Remove(element.Id);
 public void Save(string FilePath)=>File.WriteAllText(FilePath,JsonSerializer.Serialize(ReadAll()));
 public void Load(string FilePath)=>items=JsonSerializer.Deserialize<List<T>>(File.ReadAllText(FilePath)).ToDictionary(x=>x.Id);
}
