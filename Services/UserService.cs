using KBData.Dtos;

namespace kbSharpApi.Services;

/// <summary>
/// User Service - DTO-basierte Abstraktionsschicht
/// Nutzt RestApiClient für HTTP-Kommunikation
/// Konvertiert DTOs ↔ JSON automatisch
/// </summary>
public class UserService : IUserService
{
    private readonly RestApiClient mRestApiClient;

    public UserService(RestApiClient restApiClient)
    {
        mRestApiClient = restApiClient;
    }

    /// <summary>
    /// Lädt alle Benutzer
    /// </summary>
    public async Task<List<UserBasicDto>> GetAllUsersAsync()
    {
        try
        {
            var result = await mRestApiClient.GetUsersAsync<List<UserBasicDto>>();
            return result ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ GetAllUsersAsync error: {ex.Message}");
            return new();
        }
    }

    /// <summary>
    /// Lädt Details eines spezifischen Benutzers
    /// </summary>
    public async Task<UserDetailsDto?> GetUserDetailsAsync(int userId)
    {
        try
        {
            var result = await mRestApiClient.GetUserDetailsAsync<UserDetailsDto>(userId);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ GetUserDetailsAsync error: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Lädt Skills eines Benutzers
    /// </summary>
    public async Task<List<UserSkillLevelDto>> GetUserSkillsAsync(int userId)
    {
        try
        {
            var result = await mRestApiClient.GetUserSkillsAsync<List<UserSkillLevelDto>>(userId);
            return result ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ GetUserSkillsAsync error: {ex.Message}");
            return new();
        }
    }

    /// <summary>
    /// Erstellt einen neuen Benutzer
    /// </summary>
    public async Task<DataRecordDto?> CreateUserAsync(CreateUserDto mCreateUserDto)
    {
        try
        {
            var result = await mRestApiClient.CreateUserAsync<CreateUserDto>(mCreateUserDto);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ CreateUserAsync error: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Aktualisiert einen bestehenden Benutzer
    /// </summary>
    public async Task<UserDetailsDto?> UpdateUserAsync(UserDetailsDto mUpdateUserDto)
    {
        return await mRestApiClient.UpdateUserAsync<UserDetailsDto>(mUpdateUserDto.Id, mUpdateUserDto);
    }

    /// <summary>
    /// Löscht einen Benutzer
    /// </summary>
    public async Task<bool> DeleteUserAsync(int userId)
    {
        try
        {
            var result = await mRestApiClient.DeleteUserAsync(userId);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ DeleteUserAsync error: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> ImportUsersAsync(List<ImportUserDto> users)
    {
        try
        {
            var result = await mRestApiClient.ImportUsersAsync(users);
            return result != null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ ImportUsersAsync error: {ex.Message}");
            return false;
        }
    }
}
