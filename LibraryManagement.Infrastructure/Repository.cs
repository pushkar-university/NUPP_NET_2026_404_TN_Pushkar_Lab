using Microsoft.EntityFrameworkCore; using LibraryManagement.Common;
namespace LibraryManagement.Infrastructure;
public interface IRepository<T> where T:class { Task<T> GetByIdAsync(int id); Task<IEnumerable<T>> GetAllAsync(); Task AddAsync(T entity); Task Update(T entity); Task Delete(T entity); }
public class Repository<T>(LibraryManagementContext db):IRepository<T> where T:class {
 public async Task<T> GetByIdAsync(int id)=>await db.Set<T>().FindAsync(id); public async Task<IEnumerable<T>> GetAllAsync()=>await db.Set<T>().AsNoTracking().ToListAsync(); public async Task AddAsync(T e)=>await db.Set<T>().AddAsync(e); public Task Update(T e){db.Set<T>().Update(e);return Task.CompletedTask;} public Task Delete(T e){db.Set<T>().Remove(e);return Task.CompletedTask;} }
public class DbCrud<T>(IRepository<T> repo,LibraryManagementContext db):ICrudServiceAsync<T> where T:class {
 private static Guid Id(T e)=>(Guid)typeof(T).GetProperty("Id")!.GetValue(e)!;
 public async Task<bool> CreateAsync(T e){if(await ReadAsync(Id(e))!=null)return false;await repo.AddAsync(e);return true;}
 public async Task<T> ReadAsync(Guid id)=>(await repo.GetAllAsync()).FirstOrDefault(x=>Id(x)==id);
 public Task<IEnumerable<T>> ReadAllAsync()=>repo.GetAllAsync(); public async Task<IEnumerable<T>> ReadAllAsync(int page,int amount){if(page<1||amount<1)throw new ArgumentOutOfRangeException();return (await ReadAllAsync()).OrderBy(Id).Skip(checked((page-1)*amount)).Take(amount);}
 public async Task<bool> UpdateAsync(T e){if(await ReadAsync(Id(e))==null)return false;await repo.Update(e);return true;} public async Task<bool> RemoveAsync(T e){if(await ReadAsync(Id(e))==null)return false;await repo.Delete(e);return true;} public async Task<bool> SaveAsync(){await db.SaveChangesAsync();return true;}
}
