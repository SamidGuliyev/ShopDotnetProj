namespace WebApi.Application.CQRS.Users.DTOs;


public sealed record RegisterDto(string FirstName, string LastName, string Email, string Password, string RePassword, UserRole Role);

