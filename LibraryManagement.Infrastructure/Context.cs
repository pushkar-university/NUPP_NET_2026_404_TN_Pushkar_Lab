using Microsoft.EntityFrameworkCore; using LibraryManagement.Infrastructure.Models;
namespace LibraryManagement.Infrastructure;
public class LibraryManagementContext(DbContextOptions<LibraryManagementContext> options):DbContext(options){
 public DbSet<BookModel> Books=>Set<BookModel>(); public DbSet<CategoryModel> Categories=>Set<CategoryModel>(); public DbSet<MagazineModel> Magazines=>Set<MagazineModel>(); public DbSet<BookDetailModel> Details=>Set<BookDetailModel>();
 protected override void OnModelCreating(ModelBuilder m){
 m.Entity<PublicationModel>().ToTable("Publications").HasKey(x=>x.Key);m.Entity<PublicationModel>().HasAlternateKey(x=>x.Id);m.Entity<BookModel>().ToTable("Books");m.Entity<MagazineModel>().ToTable("Magazines");
 m.Entity<CategoryModel>().ToTable("Categories").HasKey(x=>x.Key);m.Entity<CategoryModel>().HasAlternateKey(x=>x.Id);m.Entity<BookDetailModel>().ToTable("BookDetails").HasKey(x=>x.Key);m.Entity<BookDetailModel>().HasAlternateKey(x=>x.Id);
 m.Entity<BookModel>().HasOne(x=>x.Category).WithMany(x=>x.Books).HasForeignKey(x=>x.CategoryId).HasPrincipalKey(x=>x.Id);
 m.Entity<BookModel>().HasOne(x=>x.Detail).WithOne(x=>x.Book).HasForeignKey<BookDetailModel>(x=>x.BookKey);
 }}
public class Factory:Microsoft.EntityFrameworkCore.Design.IDesignTimeDbContextFactory<LibraryManagementContext>{public LibraryManagementContext CreateDbContext(string[] args)=>new(new DbContextOptionsBuilder<LibraryManagementContext>().UseSqlite("Data Source=library.db").Options);}
