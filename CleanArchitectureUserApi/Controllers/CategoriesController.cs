using CleanArchitectureUserApi.Application.Common.Constants;
using CleanArchitectureUserApi.Application.Features.Categories.Commands.CreateCategory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CleanArchitectureUserApi.Application.Features.Categories.Queries.GetAllCategories;
using CleanArchitectureUserApi.Application.Features.Categories.Queries.GetCategoryById;
using CleanArchitectureUserApi.Application.Features.Categories.Commands.UpdateCategory;
using CleanArchitectureUserApi.Application.Features.Categories.Commands.DeleteCategory;
using CleanArchitectureUserApi.Application.Features.Categories.Queries.GetPagedCategories;

namespace CleanArchitectureUserApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CategoriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = $"{Roles.IngAdmin},{Roles.Secretaria}")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetAllCategoriesQuery());

            return Ok(response);
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _mediator.Send(
                    new GetCategoryByIdQuery
                    {
                        Id = id
                    });

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        [Authorize(Roles = $"{Roles.IngAdmin},{Roles.Secretaria}")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryCommand command)
        {
            command.Id = id;
            var response = await _mediator.Send(command);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        [Authorize(Roles = $"{Roles.IngAdmin},{Roles.Secretaria}")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _mediator.Send(
                    new DeleteCategoryCommand
                    {
                        Id = id
                    });

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        [Authorize]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? name = null)
        {
            var response = await _mediator.Send(
                    new GetPagedCategoriesQuery
                    {
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        Name = name
                    });

            return Ok(response);
        }

    }
}
