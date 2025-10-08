using NotesApi.DTOs.Auth;
using NotesApi.Models;
using NotesApi.Repositories;

// For JWT tokens
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace NotesApi.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        // Check if username already exists
        var existingUser = await _userRepository.GetByUsernameAsync(request.Username);
        if (existingUser != null)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Username already exists",
                User = null
            };
        }

        // Hash the password
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        // Create User object
        var user = new User
        {
            Username = request.Username,
            PasswordHash = passwordHash
        };

        // Save to database
        var userId = await _userRepository.CreateAsync(user);

        // Return success response
        return new AuthResponseDto
        {
            Success = true,
            Message = "User registered successfully",
            User = new UserDto
            {
                Id = userId,
                Username = request.Username
            }
        };
    }

    public async Task<(AuthResponseDto response, string? token)> LoginAsync(LoginRequestDto request)
    {
        // Get user by username
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        // Verify user exists AND password is correct
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            var errorResponse = new AuthResponseDto
            {
                Success = false,
                Message = "Invalid username or password",
                User = null
            };
            return (errorResponse, null);
        }

        // Generate JWT token
        var token = GenerateJwtToken(user);

        // Return success response with token
        var successResponse = new AuthResponseDto
        {
            Success = true,
            Message = "Successfully logged in",
            User = new UserDto
            {
                Id = user.Id,
                Username = user.Username
            }
        };
        return (successResponse, token);
    }

    private string GenerateJwtToken(User user)
    {
        // Read JWT configuration from appsettings.json
        // "!" guarantee that it will not be null
        var secretKey = _configuration["JwtSettings:SecretKey"]!;
        var issuer = _configuration["JwtSettings:Issuer"]!;
        var audience = _configuration["JwtSettings:Audience"]!;
        var expirationHours = int.Parse(_configuration["JwtSettings:ExpirationHours"]!);

        // Create claims (user information inside the token)
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            // Unique token identifier
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // Create signing credentials (using secret key and HS256 algorithm)
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Create the JWT token
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expirationHours),
            signingCredentials: credentials
        );

        // Write serialized token to string and return
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
