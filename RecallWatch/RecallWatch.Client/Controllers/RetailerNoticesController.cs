using Microsoft.AspNetCore.Mvc;
using RecallWatch.Client.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace RecallWatch.Client.Controllers
{
    public class RetailerNoticesController : Controller
    {
        private readonly HttpClient _client;

        // Route must match the API's RetailerNoticesController.
        private const string Endpoint = "api/v1/retailernotices";

        public RetailerNoticesController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("RecallApi");
        }

        // ==========================================
        // 1. GET ALL RETAILER NOTICES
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
                    return View(new List<RetailerNoticeViewModel>());
                }

                if (response.Headers.TryGetValues("X-Total-Count", out var totalValues) &&
                    int.TryParse(totalValues.FirstOrDefault(), out var total))
                {
                    ViewBag.TotalCount = total;
                }

                var notices = await response.Content
                    .ReadFromJsonAsync<List<RetailerNoticeViewModel>>();

                return View(notices ?? new List<RetailerNoticeViewModel>());
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Unable to retrieve retailer notices. Check the API connection.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] = "The API request timed out.";
            }

            return View(new List<RetailerNoticeViewModel>());
        }

        // ==========================================
        // 2. GET RETAILER NOTICE BY ID
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var notice = await FindNoticeAsync(id);

            if (notice == null)
                return RedirectToAction(nameof(Index));

            return View(notice);
        }

        // ==========================================
        // 3. POST - CREATE RETAILER NOTICE
        // ==========================================

        [HttpGet]
        public IActionResult Create()
        {
            return View(new RetailerNoticeViewModel
            {
                Status = "Received"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            RetailerNoticeViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                using var response = await _client.PostAsJsonAsync(
                    Endpoint, CreatePayload(model));

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Retailer notice created successfully.";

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
        // 4. PUT - REPLACE RETAILER NOTICE
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var notice = await FindNoticeAsync(id);

            if (notice == null)
                return RedirectToAction(nameof(Index));

            return View(notice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, RetailerNoticeViewModel model)
        {
            model.NoticeId = id;

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                using var response = await _client.PutAsJsonAsync(
                    $"{Endpoint}/{id}", CreatePayload(model));

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Retailer notice updated successfully.";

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
        // 5. PATCH - UPDATE STATUS ONLY
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Patch(int id)
        {
            var notice = await FindNoticeAsync(id);

            if (notice == null)
                return RedirectToAction(nameof(Index));

            return View(notice);
        }

        // Updates only the status of the notice.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Patch(int id, string status)
        {
            if (string.IsNullOrWhiteSpace(status) ||
                status.Length > 50)
            {
                TempData["Error"] = "Enter a valid status.";

                return RedirectToAction(
                    nameof(Patch), new { id });
            }

            var operations = new[]
            {
                new
                {
                    op = "replace",
                    path = "/status",
                    value = status
                }
            };

            string json = JsonSerializer.Serialize(operations);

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
                        "Retailer notice status updated successfully.";

                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = await GetErrorAsync(response);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Unable to connect to the API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] = "The API request timed out.";
            }

            return RedirectToAction(nameof(Patch), new { id });
        }

        // ==========================================
        // 6. DELETE RETAILER NOTICE
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var notice = await FindNoticeAsync(id);

            if (notice == null)
                return RedirectToAction(nameof(Index));

            return View(notice);
        }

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
                        "Retailer notice deleted successfully.";
                }
                else
                {
                    TempData["Error"] = await GetErrorAsync(response);
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Unable to connect to the API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] = "The API request timed out.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // SHARED HELPER METHODS
        // ==========================================

        private async Task<RetailerNoticeViewModel?> FindNoticeAsync(
            int id)
        {
            try
            {
                using var response = await _client.GetAsync(
                    $"{Endpoint}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content
                        .ReadFromJsonAsync<RetailerNoticeViewModel>();
                }

                TempData["Error"] = await GetErrorAsync(response);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Unable to connect to the API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] = "The API request timed out.";
            }

            return null;
        }

        // Sends only the fields the API accepts.
        private static object CreatePayload(
            RetailerNoticeViewModel model)
        {
            return new
            {
                recallId = model.RecallId,
                retailerName = model.RetailerName,
                status = model.Status
            };
        }

        // Converts API errors into readable messages.
        private static async Task<string> GetErrorAsync(
            HttpResponseMessage response)
        {
            if (response.StatusCode == HttpStatusCode.NotFound)
                return "The requested retailer notice was not found.";

            if (response.StatusCode == HttpStatusCode.Conflict)
                return "The operation conflicts with existing records.";

            if (response.StatusCode == HttpStatusCode.Unauthorized ||
                response.StatusCode == HttpStatusCode.Forbidden)
                return "API access denied. Check the API key.";

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                string message = await response.Content
                    .ReadAsStringAsync();

                return string.IsNullOrWhiteSpace(message)
                    ? "Invalid request. Check your input."
                    : message;
            }

            return $"The API returned an error " +
                   $"({(int)response.StatusCode}).";
        }
    }
}