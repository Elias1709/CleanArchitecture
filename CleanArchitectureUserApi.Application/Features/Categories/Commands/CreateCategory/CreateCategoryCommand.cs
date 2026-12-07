using CleanArchitectureUserApi.Application.Common.Responses;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommand : IRequest<ApiResponse<Guid>>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
