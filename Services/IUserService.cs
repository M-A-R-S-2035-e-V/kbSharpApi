using KBData.Dtos;

namespace kbSharpApi.Services;

public interface IUserService
{
    Task<List<UserBasicDto>> GetAllUsersAsync();
    Task<UserDetailsDto?> GetUserDetailsAsync(int userId);
    Task<List<UserSkillLevelDto>> GetUserSkillsAsync(int userId);
    
    Task<DataRecordDto?> CreateUserAsync(CreateUserDto userData);
    
    Task<UserDetailsDto?> UpdateUserAsync(UserDetailsDto userData);
    Task<bool> DeleteUserAsync(int userId);
    Task<bool> ImportUsersAsync(List<ImportUserDto> users);
}

