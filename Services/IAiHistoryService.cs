
using KBData.Dtos;

namespace kbSharpApi.Services;

public interface IAiHistoryService
{
    Task<List<AiHistoryDto>> GetHistoryListAsync();
    
    Task<AiHistoryDetailsDto?> GetAiHistoryDetailsAsync(int id);  
}

