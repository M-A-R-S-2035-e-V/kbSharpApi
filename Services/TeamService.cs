using KBData.Dtos;
namespace kbSharpApi.Services;

public class TeamService : ITeamService
{
    private readonly RestApiClient _apiClient;

    public TeamService(RestApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<TeamServiceDto>> GetTeamsAsync()
    {
        var teams = await _apiClient.GetTeamsAsync<List<TeamServiceDto>>();
        return teams ?? new List<TeamServiceDto>();
    }

    public async Task<TeamServiceDto?> GetTeamDetailsAsync(int teamId)
    {
        return await _apiClient.GetTeamDetailsAsync<TeamServiceDto>(teamId);
    }

    public async Task<DataRecordDto?> CreateTeamAsync(CreateTeamServiceDto teamData)
    {
        return await _apiClient.CreateTeamAsync<TeamServiceDto>(teamData);
    }

    public async Task<TeamServiceDto?> UpdateTeamAsync(UpdateTeamServiceDto teamData)
    {
        return await _apiClient.UpdateTeamAsync<TeamServiceDto>(teamData.Id, teamData);
    }

    public async Task<bool> DeleteTeamAsync(int teamId)
    {
        return await _apiClient.DeleteTeamAsync(teamId);
    }
}
