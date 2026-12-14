namespace LibraryManagement.Common;
public interface IEntity { Guid Id {get;set;} }
public abstract class Publication : IEntity {
 public Guid Id {get;set;} = Guid.NewGuid(); public string Title {get;set;} = ""; public int Year {get;set;} public decimal Price {get;set;}
 // Static field
 public static int CreatedCount;
 // Static constructor
 static Publication() { CreatedCount = 0; }
 // Constructor
 protected Publication() { Interlocked.Increment(ref CreatedCount); }
 // Method
 public string Describe() => $"{Title}, {Year}, {Price:F2}";
}
public class Book : Publication { public string Author {get;set;} = ""; public int Pages {get;set;} public string Isbn {get;set;} = ""; public Guid CategoryId {get;set;}
 public static Book CreateNew() => new() { Title = "Book " + Guid.NewGuid().ToString()[..8], Year = Random.Shared.Next(1990,2027), Price = Random.Shared.Next(100,1000), Pages = Random.Shared.Next(50,900), Author="Author", Isbn=Guid.NewGuid().ToString() }; }
public class Magazine : Publication { public int Issue {get;set;} public string Publisher {get;set;} = ""; public int Circulation {get;set;} public static Magazine CreateNew()=>new(){Title="Magazine",Year=2026,Price=Random.Shared.Next(20,100),Issue=Random.Shared.Next(1,13),Publisher="Press",Circulation=1000}; }
public class Category : IEntity { public Guid Id {get;set;}=Guid.NewGuid(); public string Name {get;set;}=""; public string Description {get;set;}=""; public static Category CreateNew()=>new(){Name="Category",Description="Generated"}; }
public class BookDetail : IEntity { public Guid Id {get;set;}=Guid.NewGuid(); public Guid BookId {get;set;} public string Language {get;set;}=""; public string Summary {get;set;}=""; public static BookDetail CreateNew()=>new(){Language="Ukrainian",Summary="Generated"}; }
public static class Extensions { // Extension method
 public static bool IsRecent(this Publication p) => p.Year >= 2020; }
