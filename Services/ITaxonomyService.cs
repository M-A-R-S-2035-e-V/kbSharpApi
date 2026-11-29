using KBData.Dtos;

namespace kbSharpApi.Services;

public interface ITaxonomyService
{
    Task<List<CategoryDto>> GetCategorysAsync();
    Task<List<CategorySkillDto>> GetCategorySkillsAsync(string alias);
    Task<DataRecordDto?> CreateCategoryAsync(CategoryDto category);
    Task<CategoryDto?> UpdateCategoryAsync(CategoryDto category);
    Task<bool> DeleteCategoryAsync(int categoryId);
}