using KBData.Dtos;

namespace kbSharpApi.Services;

/// <summary>
/// UserAudit Service - DTO-basierte Abstraktionsschicht
/// Nutzt RestApiClient für HTTP-Kommunikation
/// Konvertiert DTOs ↔ JSON automatisch
/// </summary>
public class UserAuditService : IUserAuditService
{
    private readonly RestApiClient mRestApiClient;

    public UserAuditService(RestApiClient restApiClient)
    {
        mRestApiClient = restApiClient;
    }

    /// <summary>
    /// Lädt alle User-Audit-Einträge
    /// </summary>
    public async Task<List<UserAuditDto>> GetAllUserAuditAsync()
    {
        try
        {
            var result = await mRestApiClient.GetUserAuditAsync<List<UserAuditDto>>();
            return result ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ GetAllUserAuditAsync error: {ex.Message}");
            return new();
        }
    }
}
