using Microsoft.AspNetCore.Mvc;
using RecallWatch.Client.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace RecallWatch.Client.Controllers;

public class ProductsController : Controller
{
    private readonly HttpClient _client;
    private const string Endpoint = "api/v1/products";

    public ProductsController(IHttpClientFactory factory)
    {
        _client = factory.CreateClient("RecallApi");
    }

    // GET: retrieve a page and its total record count.
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1)
    {
        const int pageSize = 10;
        if (page < 1 || page >= int.MaxValue / pageSize) page = 1;
        ViewBag.CurrentPage = page;
        ViewBag.HasNextPage = false;
        ViewBag.TotalCount = 0;
        try
        {
            using var response = await _client.GetAsync($"{Endpoint}?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = await ErrorAsync(response);
                return View(new List<ProductViewModel>());
            }
            var products = await response.Content.ReadFromJsonAsync<List<ProductViewModel>>() ?? new();
            if (response.Headers.TryGetValues("X-Total-Count", out var values) && int.TryParse(values.FirstOrDefault(), out int total))
            {
                ViewBag.TotalCount = total;
                ViewBag.HasNextPage = (long)page * pageSize < total;
            }
            else if (products.Count == pageSize)
            {
                var next = await _client.GetFromJsonAsync<List<ProductViewModel>>($"{Endpoint}?page={page + 1}&pageSize={pageSize}");
                ViewBag.HasNextPage = next?.Count > 0;
            }
            return View(products);
        }
        catch (HttpRequestException) { TempData["Error"] = "Unable to connect to the API."; }
        catch (TaskCanceledException) { TempData["Error"] = "The API request timed out."; }
        catch (JsonException) { TempData["Error"] = "The API returned an unexpected response."; }
        return View(new List<ProductViewModel>());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id) => await ProductPage(id, nameof(Details));
    [HttpGet]
    public IActionResult Create() => View(new ProductViewModel());

    // POST: create a product.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        return await SaveProduct(model, false);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) => await ProductPage(id, nameof(Edit));

    // PUT: replace editable product fields.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductViewModel model)
    {
        model.ProductId = id;
        if (!ModelState.IsValid) return View(model);
        return await SaveProduct(model, true);
    }

    [HttpGet]
    public async Task<IActionResult> Patch(int id) => await ProductPage(id, nameof(Patch));

    // PATCH: update only the category.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Patch(int id, string category)
    {
        if (string.IsNullOrWhiteSpace(category) || category.Length > 100)
        {
            TempData["Error"] = "Enter a category between 1 and 100 characters.";
            return RedirectToAction(nameof(Patch), new { id });
        }
        var operations = new[] { new { op = "replace", path = "/category", value = category } };
        using var content = new StringContent(JsonSerializer.Serialize(operations), Encoding.UTF8, "application/json-patch+json");
        try
        {
            using var response = await _client.PatchAsync($"{Endpoint}/{id}", content);
            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Product category updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = await ErrorAsync(response);
        }
        catch (HttpRequestException) { TempData["Error"] = "Unable to connect to the API."; }
        catch (TaskCanceledException) { TempData["Error"] = "The API request timed out."; }
        return RedirectToAction(nameof(Patch), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id) => await ProductPage(id, nameof(Delete));

    // DELETE: remove a product only if the API permits it.
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            using var response = await _client.DeleteAsync($"{Endpoint}/{id}");
            if (response.IsSuccessStatusCode) TempData["Success"] = "Product deleted successfully.";
            else TempData["Error"] = await ErrorAsync(response);
        }
        catch (HttpRequestException) { TempData["Error"] = "Unable to connect to the API."; }
        catch (TaskCanceledException) { TempData["Error"] = "The API request timed out."; }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> ProductPage(int id, string viewName)
    {
        try
        {
            using var response = await _client.GetAsync($"{Endpoint}/{id}");
            if (response.IsSuccessStatusCode)
            {
                var model = await response.Content.ReadFromJsonAsync<ProductViewModel>();
                if (model != null) return View(viewName, model);
                TempData["Error"] = "The API returned an empty product.";
            }
            else TempData["Error"] = await ErrorAsync(response);
        }
        catch (HttpRequestException) { TempData["Error"] = "Unable to connect to the API."; }
        catch (TaskCanceledException) { TempData["Error"] = "The API request timed out."; }
        catch (JsonException) { TempData["Error"] = "The API returned an unexpected response."; }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> SaveProduct(ProductViewModel model, bool edit)
    {
        var payload = new { name = model.Name, brand = model.Brand, category = model.Category };
        try
        {
            using var response = edit
                ? await _client.PutAsJsonAsync($"{Endpoint}/{model.ProductId}", payload)
                : await _client.PostAsJsonAsync(Endpoint, payload);
            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = edit ? "Product updated successfully." : "Product created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", await ErrorAsync(response));
        }
        catch (HttpRequestException) { ModelState.AddModelError("", "Unable to connect to the API."); }
        catch (TaskCanceledException) { ModelState.AddModelError("", "The API request timed out."); }
        return View(edit ? nameof(Edit) : nameof(Create), model);
    }

    private static async Task<string> ErrorAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.NotFound) return "The requested product was not found.";
        if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden) return "API access denied. Check your API key.";
        if (response.StatusCode == HttpStatusCode.Conflict || response.StatusCode == HttpStatusCode.BadRequest)
        {
            var message = await response.Content.ReadAsStringAsync();
            return string.IsNullOrWhiteSpace(message) ? "The API rejected the operation." : message;
        }
        return $"The API returned HTTP {(int)response.StatusCode}.";
    }
}
