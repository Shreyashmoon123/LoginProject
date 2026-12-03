using Login.Application.Interfaces.Repositories;
using Login.Application.Interfaces.Services;
using Login.Application.Services;
using Login.Domain.Entities;
using Login.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Login.API.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        return services;
    }
}