using Microsoft.AspNetCore.Mvc;
using RecallWatch.Client.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace RecallWatch.Client.Controllers
{
    public class RecallsController : Controller
    {
        private readonly HttpClient _client;

        private const string Endpoint = "api/v1/recalls";

        // Retrieves the configured HTTP client.
        public RecallsController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("RecallApi");
        }

        // ==========================================
        // 1. GET ALL RECALLS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1)
        {
            if (page < 1 || page >= int.MaxValue / 10)
                page = 1;

            const int pageSize = 10;

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = 0;

            try
            {
                using var response = await _client.GetAsync(
                    $"{Endpoint}?page={page}&pageSize={pageSize}");

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = await GetErrorAsync(response);
                    return View(new List<RecallViewModel>());
                }

                // Reads the total number of recalls sent by the API.
                if (response.Headers.TryGetValues("X-Total-Count", out var totalValues) &&
                    int.TryParse(totalValues.FirstOrDefault(), out var total))
                {
                    ViewBag.TotalCount = total;
                }

                var recalls = await response.Content
                    .ReadFromJsonAsync<List<RecallViewModel>>();

                return View(recalls ?? new List<RecallViewModel>());
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Unable to retrieve recalls. Check the API connection.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The API request timed out.";
            }

            return View(new List<RecallViewModel>());
        }

        // ==========================================
        // 2. GET RECALL BY ID
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var recall = await FindRecallAsync(id);

            if (recall == null)
                return RedirectToAction(nameof(Index));

            return View(recall);
        }

        // ==========================================
        // 3. POST - CREATE RECALL
        // ==========================================

        // Displays the creation form.
        [HttpGet]
        public IActionResult Create()
        {
            return View(new RecallViewModel
            {
                RecallDate = DateTime.Today
            });
        }

        // Sends the completed form to the REST API.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            RecallViewModel model)
        {
            if (model.RecallDate?.Date > DateTime.Today)
            {
                ModelState.AddModelError("RecallDate",
                    "The recall date cannot be in the future.");
            }


            if (!ModelState.IsValid)
                return View(model);

            try
            {
                using var response = await _client.PostAsJsonAsync(
                    Endpoint, CreatePayload(model));

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Recall created successfully.";

                    return RedirectToAction(nameof(Index));
                }


                ModelState.AddModelError(
                    "", await GetErrorAsync(response));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    "", "Unable to connect to the API.");
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError(
                    "", "The API request timed out.");
            }

            return View(model);
        }

        // ==========================================
        // 4. PUT - REPLACE RECALL
        // ==========================================

        // Retrieves the existing recall for editing.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var recall = await FindRecallAsync(id);

            if (recall == null)
                return RedirectToAction(nameof(Index));

            return View(recall);
        }

        // Sends all editable fields to the REST API.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, RecallViewModel model)
        {
            if (model.RecallDate?.Date > DateTime.Today)
            {
                ModelState.AddModelError("RecallDate",
                    "The recall date cannot be in the future.");
            } 

            model.RecallId = id;

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                using var response = await _client.PutAsJsonAsync(
                    $"{Endpoint}/{id}", CreatePayload(model));

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Recall updated successfully.";

                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(
                    "", await GetErrorAsync(response));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    "", "Unable to connect to the API.");
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError(
                    "", "The API request timed out.");
            }

            return View(model);
        }

        // ==========================================
        // 5. PATCH - PARTIAL UPDATE
        // ==========================================

        // Displays the partial update form.
        [HttpGet]
        public async Task<IActionResult> Patch(int id)
        {
            var recall = await FindRecallAsync(id);

            if (recall == null)
                return RedirectToAction(nameof(Index));

            return View(recall);
        }

        // Updates only the hazard description.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Patch(
            int id, string hazard)
        {
            if (string.IsNullOrWhiteSpace(hazard) ||
                hazard.Length > 2000)
            {
                TempData["Error"] =
                    "Enter a valid hazard description.";

                return RedirectToAction(
                    nameof(Patch), new { id });
            }

            // Creates the JSON Patch operation.
            var operations = new[]
            {
                new
                {
                    op = "replace",
                    path = "/hazard",
                    value = hazard
                }
            };

            string json = JsonSerializer.Serialize(operations);

            // Uses the required JSON Patch content type.
            using var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json-patch+json");

            try
            {
                using var response = await _client.PatchAsync(
                    $"{Endpoint}/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Recall hazard updated successfully.";

                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] =
                    await GetErrorAsync(response);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Unable to connect to the API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The API request timed out.";
            }

            return RedirectToAction(
                nameof(Patch), new { id });
        }

        // ==========================================
        // 6. DELETE RECALL
        // ==========================================

        // Displays the deletion confirmation page.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var recall = await FindRecallAsync(id);

            if (recall == null)
                return RedirectToAction(nameof(Index));

            return View(recall);
        }

        // Sends a DELETE request to the REST API.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                using var response = await _client.DeleteAsync(
                    $"{Endpoint}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Recall deleted successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await GetErrorAsync(response);
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Unable to connect to the API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The API request timed out.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // SHARED HELPER METHODS
        // ==========================================

        // Retrieves an individual recall from the API.
        private async Task<RecallViewModel?> FindRecallAsync(
            int id)
        {
            try
            {
                using var response = await _client.GetAsync(
                    $"{Endpoint}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content
                        .ReadFromJsonAsync<RecallViewModel>();
                }

                TempData["Error"] =
                    await GetErrorAsync(response);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Unable to connect to the API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The API request timed out.";
            }

            return null;
        }

        // Includes only fields accepted by the API DTOs.
        private static object CreatePayload(
            RecallViewModel model)
        {
            return new
            {
                productId = model.ProductId,
                title = model.Title,
                hazard = model.Hazard,
                recallDate = model.RecallDate,
                sourceUrl = model.SourceUrl
            };
        }

        // Converts API errors into readable messages.
        private static async Task<string> GetErrorAsync(
            HttpResponseMessage response)
        {
            if (response.StatusCode == HttpStatusCode.NotFound)
                return "The requested recall was not found.";

            if (response.StatusCode == HttpStatusCode.Conflict)
                return "The operation conflicts with existing records.";

            if (response.StatusCode == HttpStatusCode.Unauthorized ||
                response.StatusCode == HttpStatusCode.Forbidden)
                return "API access denied. Check the API key.";

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                string message =
                    await response.Content.ReadAsStringAsync();

                return string.IsNullOrWhiteSpace(message)
                    ? "Invalid request. Check your input."
                    : message;
            }

            return $"The API returned an error " +
                   $"({(int)response.StatusCode}).";
        }
    }
}