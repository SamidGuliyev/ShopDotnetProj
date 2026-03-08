namespace WebApi.Application.CQRS.Users.DTOs;

public sealed record LoginDto(string Email, string Password);