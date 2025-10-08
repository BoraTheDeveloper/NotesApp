using NotesApi.DTOs.Auth;

namespace NotesApi.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
    Task<(AuthResponseDto response, string? token)> LoginAsync(LoginRequestDto request);
}
