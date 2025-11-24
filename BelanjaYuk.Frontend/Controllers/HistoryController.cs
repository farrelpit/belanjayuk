using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using BelanjaYuk.Frontend.Models;

namespace BelanjaYuk.Frontend.Controllers
{
    public class HistoryController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private const string API_BASE_URL = "https://localhost:7169";

        public HistoryController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

                public async Task<IActionResult> Index(DateTime? from, DateTime? to)
        {
            var token = HttpContext.Session.GetString("JWToken");
            var idUser = HttpContext.Session.GetString("IdUser");

            Console.WriteLine($"[History] IdUser: {idUser}");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(idUser))
            {
                return RedirectToAction("Login", "Account");
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri(API_BASE_URL);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var queryString = $"api/Transactions/user/{idUser}/history";
                if (from.HasValue && to.HasValue)
                {
                    queryString += $"?from={from.Value:yyyy-MM-dd}&to={to.Value:yyyy-MM-dd}";
                }

                Console.WriteLine($"[History] Query: {queryString}");

                var response = await client.GetAsync(queryString);

                Console.WriteLine($"[History] Status: {response.StatusCode}"); 

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    Console.WriteLine($"[History] JSON Response: {json}"); 

                    var transactions = JsonSerializer.Deserialize<List<TransactionDto>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    ViewBag.DebugJson = json;
                    ViewBag.DebugCount = transactions?.Count ?? 0;
                    ViewBag.DebugIdUser = idUser;
                    ViewBag.DebugQuery = queryString;

                    Console.WriteLine($"[History] Transaction count: {transactions?.Count ?? 0}");

                    var viewModel = new HistoryViewModel
                    {
                        Transactions = transactions ?? new List<TransactionDto>(),
                        FilterFrom = from,
                        FilterTo = to,
                        CurrentUser = new UserInfoDto
                        {
                            IdUser = idUser,
                            UserName = HttpContext.Session.GetString("UserName") ?? "User",
                            Email = HttpContext.Session.GetString("Email") ?? ""
                        }
                    };

                    return View(viewModel);
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[History] API Error: {error}"); 
                    TempData["Error"] = "Gagal memuat riwayat transaksi";
                    return View(new HistoryViewModel());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[History] Exception: {ex.Message}"); 
                Console.WriteLine($"[History] Stack trace: {ex.StackTrace}");
                TempData["Error"] = "Terjadi kesalahan saat memuat data";
                return View(new HistoryViewModel());
            }
        }
                [HttpPost]
        public async Task<IActionResult> SubmitRating([FromBody] SubmitRatingRequest request)
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
            {
                return Json(new { success = false, message = "Anda harus login terlebih dahulu" });
            }

      
            if (request.Rating < 1 || request.Rating > 5)
            {
                return Json(new { success = false, message = "Rating harus antara 1-5" });
            }

            if (!string.IsNullOrEmpty(request.RatingComment))
            {
                if (request.RatingComment.Length < 5)
                {
                    return Json(new { success = false, message = "Komentar minimal 5 karakter" });
                }
                if (request.RatingComment.Length > 1000)
                {
                    return Json(new { success = false, message = "Komentar maksimal 1000 karakter" });
                }
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri(API_BASE_URL);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var ratingData = new
                {
                    rating = request.Rating,
                    ratingComment = request.RatingComment
                };

                var json = JsonSerializer.Serialize(ratingData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"api/Transactions/detail/{request.IdTransactionDetail}/rating", content);

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Rating berhasil disimpan" });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = $"Gagal menyimpan rating: {error}" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SubmitRating] Error: {ex.Message}");
                return Json(new { success = false, message = "Terjadi kesalahan" });
            }
        }

                [HttpPost]
        public async Task<IActionResult> DeleteRating([FromBody] DeleteRatingRequest request)
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
            {
                return Json(new { success = false, message = "Anda harus login terlebih dahulu" });
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri(API_BASE_URL);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await client.DeleteAsync($"api/Transactions/detail/{request.IdTransactionDetail}/rating");

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Ulasan berhasil dihapus" });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = $"Gagal menghapus ulasan: {error}" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DeleteRating] Error: {ex.Message}");
                return Json(new { success = false, message = "Terjadi kesalahan" });
            }
        }
    }

    public class SubmitRatingRequest
    {
        public string IdTransactionDetail { get; set; }
        public int Rating { get; set; }
        public string? RatingComment { get; set; }
    }

    public class DeleteRatingRequest
    {
        public string IdTransactionDetail { get; set; }
    }
}