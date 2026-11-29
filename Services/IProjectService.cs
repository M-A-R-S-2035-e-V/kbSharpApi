using KBData.Dtos;

namespace kbSharpApi.Services;

public interface IProjectService
{
    Task<List<ProjectServiceDto>> GetProjectsAsync();
    Task<ProjectDetailsDto?> GetProjectDetailsAsync(int projectId);
    Task<ImportProjectDto?> ExportProjectAsync(int projectId);
    Task<DataRecordDto?> CreateProjectAsync(CreateProjectServiceDto projectData);
    Task<ProjectServiceDto?> UpdateProjectAsync(UpdateProjectServiceDto projectData);
    Task<bool> DeleteProjectAsync(int projectId);
}

