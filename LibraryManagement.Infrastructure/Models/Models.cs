namespace LibraryManagement.Infrastructure.Models;
public abstract class PublicationModel { public int Key {get;set;} public Guid Id {get;set;} public string Title {get;set;} public int Year {get;set;} public decimal Price {get;set;} }
public class BookModel:PublicationModel { public string Author {get;set;} public int Pages {get;set;} public string Isbn {get;set;} public Guid CategoryId {get;set;} public CategoryModel Category {get;set;} public BookDetailModel Detail {get;set;} }
public class MagazineModel:PublicationModel { public int Issue {get;set;} public string Publisher {get;set;} public int Circulation {get;set;} }
public class CategoryModel { public int Key {get;set;} public Guid Id {get;set;} public string Name {get;set;} public string Description {get;set;} public List<BookModel> Books {get;set;}=new(); }
public class BookDetailModel { public int Key {get;set;} public Guid Id {get;set;} public Guid BookId {get;set;} public int BookKey {get;set;} public string Language {get;set;} public string Summary {get;set;} public BookModel Book {get;set;} }
