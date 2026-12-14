using Microsoft.AspNetCore.Mvc;using LibraryManagement.Common;using LibraryManagement.Infrastructure.Models;using LibraryManagement.REST.Models;
namespace LibraryManagement.REST.Controllers;
[ApiController,Route("api/books")]
public class BookController(ICrudServiceAsync<BookModel> service):ControllerBase {
 private static BookDto Map(BookModel x)=>new(){Id=x.Id,Title=x.Title,Author=x.Author,Year=x.Year,Price=x.Price,Pages=x.Pages,Isbn=x.Isbn,CategoryId=x.CategoryId};
 [HttpGet] public async Task<IActionResult> All(int page=1,int amount=20){if(page<1||amount<1||amount>100)return BadRequest();return Ok((await service.ReadAllAsync(page,amount)).Select(Map));}
 [HttpGet("{id:guid}")] public async Task<IActionResult> Get(Guid id){var e=await service.ReadAsync(id);return e==null?NotFound():Ok(Map(e));}
 [HttpPost] public async Task<IActionResult> Create(BookInput x){var e=new BookModel{Id=Guid.NewGuid(),Title=x.Title,Author=x.Author,Year=x.Year,Price=x.Price,Pages=x.Pages,Isbn=x.Isbn,CategoryId=x.CategoryId};await service.CreateAsync(e);await service.SaveAsync();return CreatedAtAction(nameof(Get),new{id=e.Id},Map(e));}
 [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id,BookInput x){var e=await service.ReadAsync(id);if(e==null)return NotFound();e.Title=x.Title;e.Author=x.Author;e.Year=x.Year;e.Price=x.Price;e.Pages=x.Pages;e.Isbn=x.Isbn;e.CategoryId=x.CategoryId;await service.UpdateAsync(e);await service.SaveAsync();return NoContent();}
 [HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id){var e=await service.ReadAsync(id);if(e==null)return NotFound();await service.RemoveAsync(e);await service.SaveAsync();return NoContent();}
}