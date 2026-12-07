using CleanArchitectureUserApi.Application.Common.Responses;
using MediatR;
//using Microsoft.AspNetCore.Http;

namespace CleanArchitectureUserApi.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductCommand : IRequest<ApiResponse<Guid>>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? ImageUrl1 { get; set; }
        public string? ImageUrl2 { get; set; }
        public string? ImageUrl3 { get; set; }
        public Guid CategoryId { get; set; }

        //public IFormFile? Image1 { get; set; }
        //public IFormFile? Image2 { get; set; }
        //public IFormFile? Image3 { get; set; }
    }
}
