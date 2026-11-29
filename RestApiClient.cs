using System.Net.Http.Json;
using KBData.Dtos;

namespace kbSharpApi;

/// <summary>
/// REST API Client für kbApi Server
/// Basiert auf REST-API.md Dokumentation
/// Sessions werden per SessionKey (Bearer Token) verwaltet
/// </summary>
public class RestApiClient
{
    private readonly string _baseUrl;
    private readonly HttpClient _httpClient;
    private string mSessionKey = "";

    public bool IsAuthenticated() 
    { 
        return mSessionKey != "";
    }

    public RestApiClient(string baseUrl)
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _httpClient = new HttpClient();
        Console.WriteLine($"📡 RestApiClient initialized for: {_baseUrl}");
    }

    // ==================== AUTH ====================
    
    public async Task<(bool Success, string? Message)> LoginAsync(string username, string password)
    {
        try
        {
            mSessionKey = "";
            Console.WriteLine($"🔐 Login attempt for user: {username}");
            var response = await PostAsync<LoginData>("login", new { username, password });
            
            if (response?.SessionKey != null)
            {
                mSessionKey = response.SessionKey;
                Console.WriteLine($"✅ Login successful: {mSessionKey?[..8]}...");
                return (true, "Login erfolgreich");
            }
            
            Console.WriteLine($"❌ Login failed: No SessionKey in response");
            return (false,  "Login fehlgeschlagen - Benutzerdaten überprüfen");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ LoginAsync exception: {ex.Message}");
            return (false,  $"Fehler: {ex.Message}");
        }
    }

    public async Task<bool> LogoutAsync()
    {
        var success = await DeleteAsync("logout");
        if (success)
        {
            mSessionKey = "";
            Console.WriteLine("✅ Logout successful");
        }
        return success;
    }

    // ==================== USERS ====================
    
    public async Task<T?> GetUsersAsync<T>() 
        => await GetAsync<T>("users");

    public async Task<T?> GetUserDetailsAsync<T>(int userId) 
        => await GetAsync<T>($"users/{userId}");

    public async Task<T?> GetUserSkillsAsync<T>(int userId) 
        => await GetAsync<T>($"users/{userId}/skills");

    public async Task<DataRecordDto?> CreateUserAsync<T>(object userData) 
        => await PostAsync<DataRecordDto>("users", userData);

    public async Task<T?> UpdateUserAsync<T>(int userId, object userData) 
        => await SendWithBodyAsync<T>(HttpMethod.Put, $"users/{userId}", userData);

    public async Task<bool> DeleteUserAsync(int userId)
        => await DeleteAsync($"users/{userId}");

    public async Task<DataRecordDto?> ImportUsersAsync(object importData)
        => await PostAsync<DataRecordDto>("users/import", importData);

    // ==================== TEAMS ====================
    
    public async Task<T?> GetTeamsAsync<T>() 
        => await GetAsync<T>("teams");

    public async Task<T?> GetTeamDetailsAsync<T>(int teamId) 
        => await GetAsync<T>($"teams/{teamId}");

    public async Task<T?> GetTeamUsersAsync<T>(int teamId) 
        => await GetAsync<T>($"teams/{teamId}/users");

    public async Task<DataRecordDto?> CreateTeamAsync<T>(object teamData) 
        => await PostAsync<DataRecordDto>("teams", teamData);

    public async Task<T?> UpdateTeamAsync<T>(int teamId, object teamData) 
        => await SendWithBodyAsync<T>(HttpMethod.Put, $"teams/{teamId}", teamData);

    public async Task<bool> DeleteTeamAsync(int teamId) 
        => await DeleteAsync($"teams/{teamId}");

    // ==================== PROJECTS ====================
    
    public async Task<T?> GetProjectsAsync<T>() 
        => await GetAsync<T>("projects");

    public async Task<T?> GetProjectDetailsAsync<T>(int projectId) 
        => await GetAsync<T>($"projects/{projectId}");

    public async Task<T?> GetProjectTasksAsync<T>(int projectId)
        => await GetAsync<T>($"projects/{projectId}/tasks");

    public async Task<T?> ExportProjectAsync<T>(int projectId)
        => await GetAsync<T>($"projects/{projectId}/export");

    public async Task<DataRecordDto?> CreateProjectAsync<T>(object projectData)
        => await PostAsync<DataRecordDto>("projects", projectData);

    public async Task<T?> UpdateProjectAsync<T>(int projectId, object projectData) 
        => await SendWithBodyAsync<T>(HttpMethod.Put, $"projects/{projectId}", projectData);

    public async Task<bool> DeleteProjectAsync(int projectId) 
        => await DeleteAsync($"projects/{projectId}");
    
    
    //===================== AI History ==========================
    
    public async Task<T?> GetAiHistoryAsync<T>() 
        => await GetAsync<T>("ai-history");
    
    public async Task<T?> GetAiHistoryDetailsAsync<T>(int id) 
        => await GetAsync<T>($"ai-history/{id}");
    
    
    //===================== TAXONOMY ===============================

    public async Task<T?> GetCategorysAsync<T>()
        => await GetAsync<T>("categories");

    public async Task<T?> GetCategorySkillsAsync<T>(string category)
        => await GetAsync<T>($"categories/{Uri.EscapeDataString(category)}/skills");

    public async Task<DataRecordDto?> CreateCategoryAsync(object categoryData)
        => await PostAsync<DataRecordDto>("categories", categoryData);

    public async Task<T?> UpdateCategoryAsync<T>(int categoryId, object categoryData)
        => await SendWithBodyAsync<T>(HttpMethod.Put, $"categories/{categoryId}", categoryData);

    public async Task<bool> DeleteCategoryAsync(int categoryId)
        => await DeleteAsync($"categories/{categoryId}");


    //===================== USER AUDIT ===============================

    public async Task<T?> GetUserAuditAsync<T>(int limit = 1000)
        => await GetAsync<T>($"admin/user-audit?limit={limit}");


    // ==================== GENERIC HTTP METHODS ====================

    private async Task<T?> GetAsync<T>(string endpoint)
    {
        try
        {
            var request = CreateRequest(HttpMethod.Get, endpoint);
            var response = await _httpClient.SendAsync(request);
            
            if (response.IsSuccessStatusCode)
            {
                var jsonContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"📦 GET {endpoint} response: {jsonContent[..Math.Min(150, jsonContent.Length)]}...");
                
                // Versuche zuerst als ApiResponse<T> zu deserialisieren
                try
                {
                    var options = new System.Text.Json.JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    };
                    var apiResponse = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<T>>(jsonContent, options);
                    
                    // Prüfe ob success=true AND data vorhanden ist
                    if (apiResponse != null && apiResponse.Success && apiResponse.Data != null)
                    {
                        Console.WriteLine($"✅ ApiResponse erfolgreich, data vorhanden");
                        return apiResponse.Data;
                    }
                    else if (apiResponse != null)
                    {
                        Console.WriteLine($"❌ ApiResponse.Success={apiResponse.Success}, Data={apiResponse.Data}");
                        return default;
                    }
                }
                catch (Exception ex)
                {
                    // Wenn das nicht funktioniert, versuche direkt T zu deserialisieren
                    Console.WriteLine($"ℹ ApiResponse deserialization failed: {ex.Message}");
                }
                
                // Fallback: Direkte Deserialisierung (falls kein ApiResponse-Wrapper)
                var options2 = new System.Text.Json.JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                var result = System.Text.Json.JsonSerializer.Deserialize<T>(jsonContent, options2);
                return result;
            }
            
            Console.WriteLine($"❌ GET {endpoint}: HTTP {response.StatusCode}");
            return default;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ GET {endpoint} exception: {ex.Message}");
            return default;
        }
    }

    private async Task<T?> PostAsync<T>(string endpoint, object? data = null)
    {
        try
        {
            var request = CreateRequest(HttpMethod.Post, endpoint);
            
            if (data != null)
            {
                request.Content = System.Net.Http.Json.JsonContent.Create(data);
            }

            var response = await _httpClient.SendAsync(request);
            
            if (response.IsSuccessStatusCode)
            {
                var jsonContent = await response.Content.ReadAsStringAsync();
                
                // Versuche als ApiResponse<T> zu deserialisieren
                try
                {
                    var options = new System.Text.Json.JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    };
                    var apiResponse = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<T>>(jsonContent, options);
                    
                    // Prüfe ob success=true AND data vorhanden ist
                    if (apiResponse != null && apiResponse.Success && apiResponse.Data != null)
                    {
                        Console.WriteLine($"✅ POST {endpoint} erfolgreich, data vorhanden");
                        return apiResponse.Data;
                    }
                    else if (apiResponse != null)
                    {
                        Console.WriteLine($"❌ POST {endpoint}: success={apiResponse.Success}, Message='{apiResponse.Message}'");
                        return default;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ℹ POST {endpoint} ApiResponse deserialization failed: {ex.Message}");
                }
                
                // Fallback: Direkte Deserialisierung
                var options2 = new System.Text.Json.JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                return System.Text.Json.JsonSerializer.Deserialize<T>(jsonContent, options2);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ POST {endpoint}: HTTP {response.StatusCode}");
                Console.WriteLine($"   Response: {errorContent[..Math.Min(200, errorContent.Length)]}");
            }

            return default;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ POST {endpoint} exception: {ex.Message}");
            return default;
        }
    }

    private async Task<T?> SendWithBodyAsync<T>(HttpMethod method, string endpoint, object? data = null)
    {
        try
        {
            var request = CreateRequest(method, endpoint);

            if (data != null)
            {
                request.Content = JsonContent.Create(data);
            }

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var jsonContent = await response.Content.ReadAsStringAsync();

                try
                {
                    var options = new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var apiResponse = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<T>>(jsonContent, options);

                    if (apiResponse != null && apiResponse.Success)
                    {
                        Console.WriteLine($"✅ {method} {endpoint} erfolgreich");
                        return apiResponse.Data;
                    }
                    else if (apiResponse != null)
                    {
                        Console.WriteLine($"❌ {method} {endpoint}: success={apiResponse.Success}, Message='{apiResponse.Message}'");
                        throw new HttpRequestException(apiResponse.Message ?? $"{method} {endpoint} fehlgeschlagen");
                    }
                }
                catch (HttpRequestException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ℹ {method} {endpoint} ApiResponse deserialization failed: {ex.Message}");
                }

                var options2 = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var result = System.Text.Json.JsonSerializer.Deserialize<T>(jsonContent, options2);
                return result;
            }

            Console.WriteLine($"❌ {method} {endpoint}: HTTP {response.StatusCode}");
            throw new HttpRequestException($"{method} {endpoint}: HTTP {(int)response.StatusCode}");
        }
        catch (HttpRequestException)
        {
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ {method} {endpoint} exception: {ex.Message}");
            throw;
        }
    }

    private async Task<bool> DeleteAsync(string endpoint)
    {
        try
        {
            var request = CreateRequest(HttpMethod.Delete, endpoint);
            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ DELETE {endpoint} exception: {ex.Message}");
            return false;
        }
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string endpoint)
    {
        var url = $"{_baseUrl}/api/{endpoint}";
        var request = new HttpRequestMessage(method, new Uri(url));

        if (!string.IsNullOrEmpty(mSessionKey))
        {
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", mSessionKey);
        }

        return request;
    }

    // ==================== INTERNAL DTOs ====================

    private class ApiResponse<T>
    {
        [System.Text.Json.Serialization.JsonPropertyName("success")]
        public bool Success { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("data")]
        public T Data { get; set; } = default!;
    }

    private class LoginData
    {       
        [System.Text.Json.Serialization.JsonPropertyName("sessionKey")]
         public string? SessionKey { get; set; }
         
        [System.Text.Json.Serialization.JsonPropertyName("expiresInMinutes")]
        public int ExpiresInMinutes { get; set; }
    }
}
