using KBData.Dtos;

namespace kbSharpApi.Services;

/// <summary>
/// AiHistory Service - DTO-basierte Abstraktionsschicht
/// Nutzt RestApiClient für HTTP-Kommunikation
/// Konvertiert DTOs ↔ JSON automatisch
/// </summary>
public class AiHistoryService : IAiHistoryService
{
    private readonly RestApiClient mRestApiClient;

    public AiHistoryService(RestApiClient restApiClient)
    {
        mRestApiClient = restApiClient;
    }

    /// <summary>
    /// Lädt alle AI-History-Einträge
    /// </summary>
    public async Task<List<AiHistoryDto>> GetHistoryListAsync()
    {
        try
        {
            var result = await mRestApiClient.GetAiHistoryAsync<List<AiHistoryDto>>();
            return result ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ GetHistoryListAsync error: {ex.Message}");
            return new();
        }
    }

    /// <summary>
    /// Lädt Details eines spezifischen AI-History-Eintrags
    /// </summary>
    public async Task<AiHistoryDetailsDto?> GetAiHistoryDetailsAsync(int id)
    {
        try
        {
            var result = await mRestApiClient.GetAiHistoryDetailsAsync<AiHistoryDetailsDto>(id);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ GetAiHistoryDetailsAsync error: {ex.Message}");
            return null;
        }
    }
}
