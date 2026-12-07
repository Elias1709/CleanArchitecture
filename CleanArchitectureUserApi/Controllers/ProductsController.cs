using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CleanArchitectureUserApi.Application.Features.Products.Queries.GetAllProducts;
using CleanArchitectureUserApi.Application.Features.Products.Queries.GetProductById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using CleanArchitectureUserApi.Application.Abstractions.Files;
using CleanArchitectureUserApi.Application.Common.Constants;
using CleanArchitectureUserApi.Application.Features.Products.Commands.CreateProduct;
using CleanArchitectureUserApi.Application.Features.Products.Commands.UpdateProduct;
using CleanArchitectureUserApi.Models;
using CleanArchitectureUserApi.Application.Abstractions.Persistence;
using CleanArchitectureUserApi.Application.Features.Products.Commands.DeleteProduct;
using CleanArchitectureUserApi.Application.Features.Products.Queries.GetPagedProducts;

namespace CleanArchitectureUserApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IFileStorageService _fileStorageService;
        private readonly IProductRepository _productRepository;

        public ProductsController(IMediator mediator, IFileStorageService fileStorageService, IProductRepository productRepository)
        {
            _mediator = mediator;
            _fileStorageService = fileStorageService;
            _productRepository = productRepository;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetAllProductsQuery());

            return Ok(response);
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _mediator.Send(new GetProductByIdQuery { Id = id });

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        [Authorize]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? name = null, [FromQuery] string? brand = null)
        {
            var response = await _mediator.Send(
                    new GetPagedProductsQuery
                    {
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        Name = name,
                        Brand = brand
                    });

            return Ok(response);
        }

        [Authorize(Roles = $"{Roles.IngAdmin},{Roles.Secretaria}")]
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateProductRequest request)
        {
            string? imageUrl1 = "/assets/product-placeholder.png"; ;
            string? imageUrl2 = null;
            string? imageUrl3 = null;

            if (request.Image1 is not null)
            {
                imageUrl1 = await _fileStorageService.SaveImageAsync(request.Image1.OpenReadStream(), request.Image1.FileName);
            }

            if (request.Image2 is not null)
            {
                imageUrl2 = await _fileStorageService.SaveImageAsync(request.Image2.OpenReadStream(), request.Image2.FileName);
            }

            if (request.Image3 is not null)
            {
                imageUrl3 = await _fileStorageService.SaveImageAsync(request.Image3.OpenReadStream(), request.Image3.FileName);
            }

            var command = new CreateProductCommand
            {
                Name = request.Name,
                Description = request.Description,
                Brand = request.Brand,
                Model = request.Model,
                Price = request.Price,
                Stock = request.Stock,
                CategoryId = request.CategoryId,
                ImageUrl1 = imageUrl1,
                ImageUrl2 = imageUrl2,
                ImageUrl3 = imageUrl3
            };

            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [Authorize(Roles =$"{Roles.IngAdmin},{Roles.Secretaria}")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id,[FromForm] UpdateProductRequest request)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product is null)
            {
                return NotFound();
            }

            var imageUrl1 = product.ImageUrl1;
            var imageUrl2 = product.ImageUrl2;
            var imageUrl3 = product.ImageUrl3;

            if (request.Image1 is not null)
            {
                if (!string.IsNullOrWhiteSpace(imageUrl1))
                {
                    await _fileStorageService.DeleteImageAsync(imageUrl1);
                }

                imageUrl1 = await _fileStorageService.SaveImageAsync(request.Image1.OpenReadStream(), request.Image1.FileName);
            }

            if (request.Image2 is not null)
            {
                if (!string.IsNullOrWhiteSpace(imageUrl2))
                {
                    await _fileStorageService.DeleteImageAsync(imageUrl2);
                }

                imageUrl2 = await _fileStorageService.SaveImageAsync(request.Image2.OpenReadStream(), request.Image2.FileName);
            }

            if (request.Image3 is not null)
            {
                if (!string.IsNullOrWhiteSpace(imageUrl3))
                {
                    await _fileStorageService.DeleteImageAsync(imageUrl3);
                }

                imageUrl3 = await _fileStorageService.SaveImageAsync(request.Image3.OpenReadStream(), request.Image3.FileName);
            }

            var command = new UpdateProductCommand
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                Brand = request.Brand,
                Model = request.Model,
                Price = request.Price,
                Stock = request.Stock,
                CategoryId = request.CategoryId,
                ImageUrl1 = imageUrl1,
                ImageUrl2 = imageUrl2,
                ImageUrl3 = imageUrl3
            };

            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [Authorize(Roles =$"{Roles.IngAdmin},{Roles.Secretaria}")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product is null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(product.ImageUrl1))
            {
                await _fileStorageService.DeleteImageAsync(product.ImageUrl1);
            }

            if (!string.IsNullOrWhiteSpace(product.ImageUrl2))
            {
                await _fileStorageService.DeleteImageAsync(product.ImageUrl2);
            }

            if (!string.IsNullOrWhiteSpace(product.ImageUrl3))
            {
                await _fileStorageService.DeleteImageAsync(product.ImageUrl3);
            }

            var response = await _mediator.Send(
                    new DeleteProductCommand
                    {
                        Id = id
                    });

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }
    }
}
