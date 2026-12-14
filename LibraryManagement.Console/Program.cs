using LibraryManagement.Common;
var service=new AsyncCrudService<Book>("books.json"); int count=0; object sync=new(); using var signal=new AutoResetEvent(false); using var semaphore=new Semaphore(4,4);
Parallel.For(0,1000,i=>{semaphore.WaitOne();try{service.CreateAsync(Book.CreateNew()).GetAwaiter().GetResult();lock(sync){count++;}}finally{semaphore.Release();}});
signal.Set();signal.WaitOne(); var books=(await service.ReadAllAsync()).ToArray(); Console.WriteLine($"Created: {count}");
foreach(var (name,values) in new[]{("Pages",books.Select(b=>(decimal)b.Pages)),("Price",books.Select(b=>b.Price)),("Year",books.Select(b=>(decimal)b.Year))}) Console.WriteLine($"{name}: min={values.Min()}, max={values.Max()}, avg={values.Average():F2}");
Console.WriteLine($"Page 1: {(await service.ReadAllAsync(1,10)).Count()}"); await service.SaveAsync();
