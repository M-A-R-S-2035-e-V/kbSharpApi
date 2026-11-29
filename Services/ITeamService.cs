using KBData.Dtos;
namespace kbSharpApi.Services;

public interface ITeamService
{
    Task<List<TeamServiceDto>> GetTeamsAsync();
    Task<TeamServiceDto?> GetTeamDetailsAsync(int teamId);
    Task<DataRecordDto?> CreateTeamAsync(CreateTeamServiceDto teamData);
    Task<TeamServiceDto?> UpdateTeamAsync(UpdateTeamServiceDto teamData);
    Task<bool> DeleteTeamAsync(int teamId);
}
