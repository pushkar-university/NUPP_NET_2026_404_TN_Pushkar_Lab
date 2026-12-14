using LibraryManagement.Common;
var service = new CrudService<Book>(); service.Created += b=>Console.WriteLine("Created: "+b.Title);
var book=Book.CreateNew(); service.Create(book); service.Create(Book.CreateNew());
Console.WriteLine(service.Read(book.Id).Describe()); book.Title="Updated book"; service.Update(book);
foreach(var b in service.ReadAll()) Console.WriteLine(b.Describe());
service.Remove(book); service.Save("books.json"); service.Load("books.json"); Console.WriteLine($"Remaining: {service.ReadAll().Count()}");
