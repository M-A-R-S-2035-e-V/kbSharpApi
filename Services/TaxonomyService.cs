using KBData.Dtos;

namespace kbSharpApi.Services;

public class TaxonomyService : ITaxonomyService
{
    private readonly RestApiClient mApiClient;

    public TaxonomyService(RestApiClient restApiClient)
    {
        mApiClient = restApiClient;
    }
    
    public async Task<List<CategoryDto>> GetCategorysAsync()
    {
        var items = await mApiClient.GetCategorysAsync<List<CategoryDto>>();
        return items ?? new List<CategoryDto>();
    }

    public async Task<List<CategorySkillDto>> GetCategorySkillsAsync(string alias)
    {
        try
        {
            var items = await mApiClient.GetCategorySkillsAsync<List<CategorySkillDto>>(alias);
            return items ?? new List<CategorySkillDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ GetCategorySkillsAsync error: {ex.Message}");
            return new List<CategorySkillDto>();
        }
    }

    public async Task<DataRecordDto?> CreateCategoryAsync(CategoryDto category)
    {
        try
        {
            return await mApiClient.CreateCategoryAsync(category);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ CreateCategoryAsync error: {ex.Message}");
            return null;
        }
    }

    public async Task<CategoryDto?> UpdateCategoryAsync(CategoryDto category)
    {
        try
        {
            if (category.Id == null) return null;
            return await mApiClient.UpdateCategoryAsync<CategoryDto>(category.Id.Value, category);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ UpdateCategoryAsync error: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> DeleteCategoryAsync(int categoryId)
    {
        try
        {
            return await mApiClient.DeleteCategoryAsync(categoryId);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ DeleteCategoryAsync error: {ex.Message}");
            return false;
        }
    }
}