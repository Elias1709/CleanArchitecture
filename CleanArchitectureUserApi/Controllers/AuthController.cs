using CleanArchitectureUserApi.Application.Features.Auth.Register;
using CleanArchitectureUserApi.Application.Features.Auth.Login;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using CleanArchitectureUserApi.Application.DTOs;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using CleanArchitectureUserApi.Application.Common.Responses;
using CleanArchitectureUserApi.Application.Features.Auth.AssignRole;
using CleanArchitectureUserApi.Application.Common.Constants;
using CleanArchitectureUserApi.Application.Features.Auth.GetUserRoles;
using CleanArchitectureUserApi.Application.Features.Auth.RemoveRole;

namespace CleanArchitectureUserApi.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command)
    {
        var response = await _mediator.Send(command);

        if (!response.Success)
            return BadRequest(response);

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        var response = await _mediator.Send(command);

        if (!response.Success)
            return Unauthorized(response);

        return Ok(response);
    }

    [Authorize(Roles = Roles.IngAdmin)]
    [HttpPost("assign-role")]
    public async Task<IActionResult> AssignRole([FromBody] AssignRoleCommand command)
    {
        var response = await _mediator.Send(command);

        if (!response.Success)
            return BadRequest(response);

        return Ok(response);
    }

    [Authorize(Roles = Roles.IngAdmin)]
    [HttpGet("user-roles/{email}")]
    public async Task<IActionResult> GetUserRoles(string email)
    {
        var response = await _mediator.Send(new GetUserRolesQuery
                {
                    Email = email
                });

        return Ok(response);
    }

    [Authorize(Roles = Roles.IngAdmin)]
    [HttpDelete("remove-role")]
    public async Task<IActionResult> RemoveRole([FromBody] RemoveRoleCommand command)
    {
        var response = await _mediator.Send(command);

        if (!response.Success)
            return BadRequest(response);

        return Ok(response);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier) ?.Value;

        var email = User.FindFirst(ClaimTypes.Email) ?.Value;

        return Ok(
            new ApiResponse<CurrentUserDto>(true, "Usuario autenticado.",
                new CurrentUserDto
                {
                    UserId = userId ?? string.Empty,
                    Email = email ?? string.Empty
                }
            )
        );
    }
}
