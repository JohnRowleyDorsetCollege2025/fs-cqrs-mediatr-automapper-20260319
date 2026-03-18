using System.Net;
using System.Net.Http.Json;
using CqrsDemo.BlazorApp.Models;

namespace CqrsDemo.BlazorApp.Services;

/// <summary>
/// Typed HttpClient service that wraps all calls to the Products API.
///
/// Using a typed HttpClient (registered via AddHttpClient&lt;T&gt;) means:
///   • The base address is configured once in Program.cs.
///   • The service can be injected anywhere via DI.
///   • HttpClient lifetime is managed correctly (no socket exhaustion).
/// </summary>
public class ProductApiService(HttpClient http)
{
    // ── Queries ─────────────────────────────────────────────────────────────

    public async Task<List<ProductDto>> GetAllAsync()
    {
        return await http.GetFromJsonAsync<List<ProductDto>>("api/products")
               ?? [];
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var response = await http.GetAsync($"api/products/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDto>();
    }

    // ── Commands ─────────────────────────────────────────────────────────────

    public async Task<ProductDto?> CreateAsync(CreateProductRequest request)
    {
        var response = await http.PostAsJsonAsync("api/products", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDto>();
    }

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductRequest request)
    {
        var response = await http.PutAsJsonAsync($"api/products/{id}", request);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDto>();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await http.DeleteAsync($"api/products/{id}");
        return response.IsSuccessStatusCode;
    }
}
