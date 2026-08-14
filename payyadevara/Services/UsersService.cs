using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using payyadevara.DTO;
using payyadevara.Models;
using payyadevara.Repositories;

namespace payyadevara.Services;

public class UsersService(
    IUsersRepository usersRepository,
    IMapper mapper,
    IPasswordHasher<Users> passwordHasher,
    IConfiguration configuration,
    ILogger<UsersService> logger) : IUsersService
{
    public Users Register(RegisterDTO registerDTO)
    {
        try
        {
            var normalizedEmail =
                registerDTO.Email.Trim().ToLowerInvariant();

            if (usersRepository.EmailExists(normalizedEmail))
            {
                throw new InvalidOperationException(
                    "An account with this email already exists.");
            }

            var user = mapper.Map<Users>(registerDTO);

            user.Email = normalizedEmail;
            user.Password = passwordHasher.HashPassword(
                user,
                registerDTO.Password);

            return usersRepository.Add(user);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "User registration failed.");
            throw;
        }
    }

    public AuthenticationResponseDTO Login(LoginDTO loginDTO)
    {
        try
        {
            var user = usersRepository.GetById(loginDTO.UserId)
                ?? throw new UnauthorizedAccessException(
                    "Invalid UserID or password.");

            var passwordResult = passwordHasher.VerifyHashedPassword(
                user,
                user.Password,
                loginDTO.Pass);

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException(
                    "Invalid UserID or password.");
            }

            var expiryMinutes =
                configuration.GetValue<int?>("Jwt:ExpiryMinutes") ?? 60;

            var expiresAt =
                DateTime.UtcNow.AddMinutes(expiryMinutes);

            return new AuthenticationResponseDTO
            {
                UserID = user.UserID,
                Name = user.Name,
                Token = CreateToken(user, expiresAt),
                ExpiresAt = expiresAt
            };
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Login failed for user {UserID}.",
                loginDTO.UserId);

            throw;
        }
    }

    private string CreateToken(Users user, DateTime expiresAt)
    {
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Jwt:Key is not configured.");

        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.UserID.ToString()),

            new Claim(
                ClaimTypes.Name,
                user.Name),

            new Claim(
                ClaimTypes.Email,
                user.Email)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}