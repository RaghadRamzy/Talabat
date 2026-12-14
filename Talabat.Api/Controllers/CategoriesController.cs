using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Application.Features.categories.Command.Create;
using Talabat.Application.Features.categories.Command.Delete;
using Talabat.Application.Features.categories.Command.Update;
using Talabat.Application.Features.categories.Query.GetById;
using Talabat.Application.Features.categories.Query.GetAll;

namespace Talabat.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ISender _sender;

        public CategoriesController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories(
            CancellationToken cancellationToken)
        {
            var categories = await _sender.Send(
                new GetAllCategoryQuery(),
                cancellationToken);

            return Ok(categories);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategoryById(
            int id,
            CancellationToken cancellationToken)
        {
            var category = await _sender.Send(
                new GetCategoryByIdQuery(id),
                cancellationToken);

            if (category == null)
                return NotFound(new { Message = "Category not found." });

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            CreateCategoryCommand command,
            CancellationToken cancellationToken)
        {
            var categoryId = await _sender.Send(command, cancellationToken);

            return StatusCode(201, new
            {
                Id = categoryId,
                Message = "Category created successfully."
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategory(
            int id,
            UpdateCategoryCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;

            var result = await _sender.Send(command, cancellationToken);

            if (!result)
                return NotFound(new { Message = "Category not found." });

            return Ok(new { Message = "Category updated successfully." });
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new DeleteCategoryCommand(id),
                cancellationToken);

            if (!result)
                return NotFound(new { Message = "Category not found." });

            return Ok(new { Message = "Category deleted successfully." });
        }
    }
}
