using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using MyTaskApp.Models;

namespace MyTaskApp.Services;

public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public ApiException(HttpStatusCode statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}

public class ApiService
{
    private const string CookieKey = "auth_cookie";
    private const string BaseUrlKey = "api_base_url";

    private readonly HttpClient _http;

    public ApiService()
    {
        _http = new HttpClient(new HttpClientHandler
        {
            UseCookies = false,
            AllowAutoRedirect = false
        });
        _http.Timeout = TimeSpan.FromSeconds(30);
    }

    public string BaseUrl
    {
        get => Preferences.Default.Get(BaseUrlKey, "http://192.168.4.15:8888/").TrimEnd('/');
        set => Preferences.Default.Set(BaseUrlKey, value.TrimEnd('/'));
    }

    public string? AuthCookie
    {
        get => Preferences.Default.Get<string?>(CookieKey, null);
        private set
        {
            if (string.IsNullOrEmpty(value))
                Preferences.Default.Remove(CookieKey);
            else
                Preferences.Default.Set(CookieKey, value);
        }
    }

    public bool IsAuthenticated => !string.IsNullOrEmpty(AuthCookie);

    public string? CurrentUserName { get; set; }
    public string? CurrentUserEmail { get; set; }
    public List<string> CurrentUserRoles { get; set; } = new();

    public void Logout()
    {
        AuthCookie = null;
        CurrentUserName = null;
        CurrentUserEmail = null;
        CurrentUserRoles = new List<string>();
    }

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private HttpRequestMessage BuildRequest(HttpMethod method, string path, object? body = null)
    {
        var req = new HttpRequestMessage(method, BaseUrl + path);
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        if (!string.IsNullOrEmpty(AuthCookie))
            req.Headers.TryAddWithoutValidation("Cookie", AuthCookie);
        if (body != null)
            req.Content = new StringContent(JsonSerializer.Serialize(body, JsonOpts), Encoding.UTF8, "application/json");
        return req;
    }

    private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct = default)
    {
        var resp = await _http.SendAsync(req, ct);

        if (resp.Headers.TryGetValues("Set-Cookie", out var setCookies))
        {
            var parts = setCookies.SelectMany(c => c.Split(',', StringSplitOptions.TrimEntries))
                                  .Where(s => s.Contains('=') && !s.TrimStart().StartsWith("expires", StringComparison.OrdinalIgnoreCase))
                                  .Select(s => s.Split(';')[0].Trim())
                                  .Where(s => !string.IsNullOrEmpty(s))
                                  .Distinct();
            var joined = string.Join("; ", parts);
            if (!string.IsNullOrEmpty(joined))
                AuthCookie = joined;
        }

        return resp;
    }

    private static async Task<string> ReadBodyAsync(HttpResponseMessage resp)
    {
        var body = await resp.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(body))
            return resp.StatusCode.ToString();
        return body.Length > 400 ? body.Substring(0, 400) : body;
    }

    private async Task EnsureSuccessAsync(HttpResponseMessage resp, CancellationToken ct)
    {
        if (!resp.IsSuccessStatusCode)
        {
            var text = await ReadBodyAsync(resp);
            if (resp.StatusCode == HttpStatusCode.Unauthorized)
                AuthCookie = null;
            throw new ApiException(resp.StatusCode, text);
        }
    }

    private async Task<T> SendJsonAsync<T>(HttpRequestMessage req, CancellationToken ct = default)
    {
        using var resp = await SendAsync(req, ct);
        await EnsureSuccessAsync(resp, ct);
        var text = await resp.Content.ReadAsStringAsync(ct);
        if (string.IsNullOrEmpty(text))
            return default!;
        return JsonSerializer.Deserialize<T>(text, JsonOpts)!;
    }

    private async Task SendNoContentAsync(HttpRequestMessage req, CancellationToken ct = default)
    {
        using var resp = await SendAsync(req, ct);
        await EnsureSuccessAsync(resp, ct);
    }

    public async Task<UserDTO> LoginAsync(string email, string password, bool rememberMe, CancellationToken ct = default)
    {
        var dto = new SignInDTO { email = email, password = password, rememberMe = rememberMe };
        var user = await SendJsonAsync<UserDTO>(BuildRequest(HttpMethod.Post, "/api/Login", dto), ct);
        CurrentUserName = user?.name;
        CurrentUserEmail = user?.email;
        CurrentUserRoles = user?.roles ?? new List<string>();
        return user!;
    }

    public async Task<UserDTO> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var user = await SendJsonAsync<UserDTO>(BuildRequest(HttpMethod.Get, "/api/Login"), ct);
        CurrentUserName = user?.name;
        CurrentUserEmail = user?.email;
        CurrentUserRoles = user?.roles ?? new List<string>();
        return user!;
    }

    public Task ChangePasswordAsync(string oldPass, string newPass, CancellationToken ct = default)
    {
        var dto = new ChangePassDTO { oldPass = oldPass, newPass = newPass };
        return SendNoContentAsync(BuildRequest(HttpMethod.Post, "/api/ChangePass", dto), ct);
    }

    public Task<List<MyTask>> GetTasksAsync(CancellationToken ct = default)
        => SendJsonAsync<List<MyTask>>(BuildRequest(HttpMethod.Get, "/api/Tasks"), ct);

    public Task<MyTask> GetTaskAsync(int id, CancellationToken ct = default)
        => SendJsonAsync<MyTask>(BuildRequest(HttpMethod.Get, $"/api/Tasks/{id}"), ct);

    public Task<MyTask> CreateTaskAsync(MyTask task, CancellationToken ct = default)
        => SendJsonAsync<MyTask>(BuildRequest(HttpMethod.Post, "/api/Tasks", task), ct);

    public Task<MyTask> UpdateTaskAsync(int id, MyTask task, CancellationToken ct = default)
        => SendJsonAsync<MyTask>(BuildRequest(HttpMethod.Put, $"/api/Tasks/{id}", task), ct);

    public Task ArchiveTaskAsync(int id, CancellationToken ct = default)
        => SendNoContentAsync(BuildRequest(HttpMethod.Delete, $"/api/Tasks/{id}", true), ct);

    public Task DeleteTaskAsync(int id, CancellationToken ct = default)
        => SendNoContentAsync(BuildRequest(HttpMethod.Delete, $"/api/Tasks/{id}", false), ct);

    public Task ChangeStatusAsync(int taskId, int statusId, CancellationToken ct = default)
        => SendNoContentAsync(BuildRequest(HttpMethod.Post, $"/api/ChangeState?TaskId={taskId}&StateId={statusId}"), ct);

    public Task<List<Status>> GetStatusesAsync(CancellationToken ct = default)
        => SendJsonAsync<List<Status>>(BuildRequest(HttpMethod.Get, "/api/TaskStatus"), ct);

    public Task<List<TypeTask>> GetTypesAsync(CancellationToken ct = default)
        => SendJsonAsync<List<TypeTask>>(BuildRequest(HttpMethod.Get, "/api/TaskTypes"), ct);

    public Task<List<ExecutorTask>> GetExecutorsAsync(CancellationToken ct = default)
        => SendJsonAsync<List<ExecutorTask>>(BuildRequest(HttpMethod.Get, "/api/Executors"), ct);

    public async Task<int> AddTimeSpentAsync(int taskId, int duration, CancellationToken ct = default)
    {
        var dto = new TimeSpentDTO { taskId = taskId, duration = duration };
        return await SendJsonAsync<int>(BuildRequest(HttpMethod.Post, "/api/TimeSpent", dto), ct);
    }
}
