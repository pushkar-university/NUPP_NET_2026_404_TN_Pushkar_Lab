using LibraryManagement.Infrastructure; using LibraryManagement.Infrastructure.Models; using Microsoft.EntityFrameworkCore;
await using var db=new Factory().CreateDbContext(args); await db.Database.MigrateAsync();
var categories=new DbCrud<CategoryModel>(new Repository<CategoryModel>(db),db);var books=new DbCrud<BookModel>(new Repository<BookModel>(db),db);
var c=new CategoryModel{Id=Guid.NewGuid(),Name="Science",Description="Science books"};await categories.CreateAsync(c);await categories.SaveAsync();
var b=new BookModel{Id=Guid.NewGuid(),Title="Physics",Author="A. Smith",Year=2024,Price=250,Pages=320,Isbn="123456",CategoryId=c.Id};await books.CreateAsync(b);await books.SaveAsync();foreach(var item in await books.ReadAllAsync())Console.WriteLine($"{item.Id}: {item.Title}, {item.Pages} pages");
