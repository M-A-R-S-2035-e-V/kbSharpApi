using KBData.Dtos;

namespace kbSharpApi.Services;

public interface IUserAuditService
{
    Task<List<UserAuditDto>> GetAllUserAuditAsync();
}
