using System.Collections; using System.Collections.Concurrent; using System.Text.Json;
namespace LibraryManagement.Common;
public interface ICrudServiceAsync<T> : IEnumerable<T> { Task<bool> CreateAsync(T element); Task<T> ReadAsync(Guid id); Task<IEnumerable<T>> ReadAllAsync(); Task<IEnumerable<T>> ReadAllAsync(int page,int amount); Task<bool> UpdateAsync(T element); Task<bool> RemoveAsync(T element); Task<bool> SaveAsync(); }
public class AsyncCrudService<T>(string filePath) : ICrudServiceAsync<T> where T:IEntity {
 private readonly ConcurrentDictionary<Guid,T> items=new(); private readonly SemaphoreSlim gate=new(1);
 public Task<bool> CreateAsync(T e)=>Task.FromResult(items.TryAdd(e.Id,e));
 public Task<T> ReadAsync(Guid id)=>Task.FromResult(items.TryGetValue(id,out var e)?e:default);
 public Task<IEnumerable<T>> ReadAllAsync()=>Task.FromResult<IEnumerable<T>>(items.Values.OrderBy(x=>x.Id).ToArray());
 public async Task<IEnumerable<T>> ReadAllAsync(int page,int amount){if(page<1||amount<1)throw new ArgumentOutOfRangeException();return (await ReadAllAsync()).Skip(checked((page-1)*amount)).Take(amount);}
 public Task<bool> UpdateAsync(T e)=>Task.FromResult(items.TryGetValue(e.Id,out var old)&&items.TryUpdate(e.Id,e,old));
 public Task<bool> RemoveAsync(T e)=>Task.FromResult(items.TryRemove(e.Id,out _));
 public async Task<bool> SaveAsync(){await gate.WaitAsync();try{await using var f=File.Create(filePath);await JsonSerializer.SerializeAsync(f,await ReadAllAsync());return true;}finally{gate.Release();}}
 public IEnumerator<T> GetEnumerator()=>items.Values.ToArray().AsEnumerable().GetEnumerator(); IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
}
