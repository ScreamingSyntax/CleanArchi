using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Exceptions;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Constants;
using CleanArchitecture.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Auth;

public class UserService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : IUserService
{
    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        if (!Roles.All.Contains(dto.Role))
            throw new ValidationException(nameof(dto.Role), $"Role must be one of: {string.Join(", ", Roles.All)}.");

        if (!await roleManager.RoleExistsAsync(dto.Role))
            throw new BadRequestException($"Role '{dto.Role}' does not exist.");

        var existing = await userManager.FindByEmailAsync(dto.Email);
        if (existing is not null)
            throw new BadRequestException("A user with this email already exists.");

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            DateOfBirth = DateTime.SpecifyKind(dto.DateOfBirth, DateTimeKind.Utc)
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            throw new ValidationException(errors);
        }

        await userManager.AddToRoleAsync(user, dto.Role);

        return await MapToDtoAsync(user);
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await userManager.Users.ToListAsync();
        var dtos = new List<UserDto>();
        foreach (var u in users)
            dtos.Add(await MapToDtoAsync(u));
        return dtos;
    }

    public async Task<UserDto> GetByIdAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id)
            ?? throw new NotFoundException($"User with id '{id}' was not found.");
        return await MapToDtoAsync(user);
    }

    public async Task DeleteAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id)
            ?? throw new NotFoundException($"User with id '{id}' was not found.");

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            throw new ValidationException(errors);
        }
    }

    private async Task<UserDto> MapToDtoAsync(ApplicationUser user) => new()
    {
        Id = user.Id,
        Email = user.Email ?? string.Empty,
        FullName = user.FullName,
        DateOfBirth = user.DateOfBirth,
        IsActive = user.IsActive,
        Roles = await userManager.GetRolesAsync(user)
    };
}
