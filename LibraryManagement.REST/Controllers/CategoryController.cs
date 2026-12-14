using Microsoft.AspNetCore.Mvc;using LibraryManagement.Common;using LibraryManagement.Infrastructure.Models;using LibraryManagement.REST.Models;
namespace LibraryManagement.REST.Controllers;
[ApiController,Route("api/categories")]
public class CategoryController(ICrudServiceAsync<CategoryModel> service):ControllerBase {
 private static CategoryDto Map(CategoryModel x)=>new(){Id=x.Id,Name=x.Name,Description=x.Description};
 [HttpGet] public async Task<IActionResult> All(int page=1,int amount=20){if(page<1||amount<1||amount>100)return BadRequest();return Ok((await service.ReadAllAsync(page,amount)).Select(Map));}
 [HttpGet("{id:guid}")] public async Task<IActionResult> Get(Guid id){var e=await service.ReadAsync(id);return e==null?NotFound():Ok(Map(e));}
 [HttpPost] public async Task<IActionResult> Create(CategoryInput x){var e=new CategoryModel{Id=Guid.NewGuid(),Name=x.Name,Description=x.Description};await service.CreateAsync(e);await service.SaveAsync();return CreatedAtAction(nameof(Get),new{id=e.Id},Map(e));}
 [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id,CategoryInput x){var e=await service.ReadAsync(id);if(e==null)return NotFound();e.Name=x.Name;e.Description=x.Description;await service.UpdateAsync(e);await service.SaveAsync();return NoContent();}
 [HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id){var e=await service.ReadAsync(id);if(e==null)return NotFound();await service.RemoveAsync(e);await service.SaveAsync();return NoContent();}
}