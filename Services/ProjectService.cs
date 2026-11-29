using KBData.Dtos;

namespace kbSharpApi.Services;

public class ProjectService : IProjectService
{
    private readonly RestApiClient mApiClient;

    public ProjectService(RestApiClient apiClient)
    {
        this.mApiClient = apiClient;
    }

    public async Task<List<ProjectServiceDto>> GetProjectsAsync()
    {
        var projects = await mApiClient.GetProjectsAsync<List<ProjectServiceDto>>();
        return projects ?? new List<ProjectServiceDto>();
    }

    public async Task<ProjectDetailsDto?> GetProjectDetailsAsync(int projectId)
    {
        try
        {
            var result = await mApiClient.GetProjectDetailsAsync<ProjectDetailsDto>(projectId);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ GetProjectDetailsAsync error: {ex.Message}");
            return null;
        }
    }

    public async Task<ImportProjectDto?> ExportProjectAsync(int projectId)
    {
        try
        {
            var result = await mApiClient.ExportProjectAsync<ImportProjectDto>(projectId);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ ExportProjectAsync error: {ex.Message}");
            return null;
        }
    }

    public async Task<DataRecordDto?> CreateProjectAsync(CreateProjectServiceDto projectData)
    {
        return await mApiClient.CreateProjectAsync<ProjectServiceDto>(projectData);
    }

    public async Task<ProjectServiceDto?> UpdateProjectAsync(UpdateProjectServiceDto projectData)
    {
        return await mApiClient.UpdateProjectAsync<ProjectServiceDto>(projectData.Id, projectData);
    }

    public async Task<bool> DeleteProjectAsync(int projectId)
    {
        return await mApiClient.DeleteProjectAsync(projectId);
    }
}
