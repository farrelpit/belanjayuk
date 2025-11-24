using BelanjaYuk.Frontend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace BelanjaYuk.Frontend.Controllers
{
    public class SellerController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private const string API_BASE_URL = "https://localhost:7169";

        public SellerController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public static async Task<SellerStatusDto?> GetSellerStatus(IHttpClientFactory clientFactory, string apiBaseUrl, string token, string idUser)
        {
            var client = clientFactory.CreateClient();
            client.BaseAddress = new Uri(apiBaseUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await client.GetAsync($"api/Seller/user/{idUser}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var seller = JsonSerializer.Deserialize<SellerStatusDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return seller;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Seller] Error checking seller status: {ex.Message}");
            }

            return null;
        }

                public async Task<IActionResult> Register()
        {
            var token = HttpContext.Session.GetString("JWToken");
            var idUser = HttpContext.Session.GetString("IdUser");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(idUser))
            {
                return RedirectToAction("Login", "Account");
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri(API_BASE_URL);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await client.GetAsync($"api/Seller/user/{idUser}");

                if (response.IsSuccessStatusCode)
                {
    
                    TempData["Info"] = "Anda sudah memiliki toko.";
                    return RedirectToAction("Dashboard", "Seller");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Seller] Error checking existing seller: {ex.Message}");
            }

            var viewModel = new SellerRegisterViewModel
            {
                CurrentUser = new UserInfoDto
                {
                    IdUser = idUser,
                    UserName = HttpContext.Session.GetString("UserName") ?? "User",
                    Email = HttpContext.Session.GetString("Email") ?? ""
                }
            };

            return View(viewModel);
        }

                [HttpPost]
        public async Task<IActionResult> Register([FromBody] SellerRegisterRequest request)
        {
            var token = HttpContext.Session.GetString("JWToken");
            var idUser = HttpContext.Session.GetString("IdUser");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(idUser))
            {
                return Json(new { success = false, message = "Anda harus login terlebih dahulu" });
            }

            if (string.IsNullOrWhiteSpace(request.StoreName) || request.StoreName.Length < 3 || request.StoreName.Length > 40)
            {
                return Json(new { success = false, message = "Nama toko harus 3-40 karakter" });
            }

            if (string.IsNullOrWhiteSpace(request.SellerDesc) || request.SellerDesc.Length < 30)
            {
                return Json(new { success = false, message = "Deskripsi minimal 30 karakter" });
            }

            if (string.IsNullOrWhiteSpace(request.Address) || request.Address.Length < 10)
            {
                return Json(new { success = false, message = "Alamat minimal 10 karakter" });
            }

            if (!request.IsAgree)
            {
                return Json(new { success = false, message = "Anda harus menyetujui persyaratan" });
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri(API_BASE_URL);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var registerData = new
                {
                    IdUser = idUser,
                    StoreName = request.StoreName.Trim(),
                    PhoneNumber = request.PhoneNumber?.Trim(),
                    SellerDesc = request.SellerDesc.Trim(),
                    Address = request.Address.Trim(),
                    IsAgree = request.IsAgree
                };

                var json = JsonSerializer.Serialize(registerData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/Seller/register", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<ApiResponse>(responseJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    HttpContext.Session.SetString("IsSeller", "true");
                    HttpContext.Session.SetString("StoreName", request.StoreName);

                    return Json(new
                    {
                        success = true,
                        message = "Toko berhasil dibuat! Selamat datang di BelanjaYuk Seller.",
                        redirectUrl = Url.Action("Dashboard", "Seller")
                    });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    var errorResult = JsonSerializer.Deserialize<ErrorResponse>(error,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    return Json(new
                    {
                        success = false,
                        message = errorResult?.Message ?? "Gagal membuat toko. Silakan coba lagi."
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Seller] Register error: {ex.Message}");
                return Json(new { success = false, message = $"Terjadi kesalahan: {ex.Message}" });
            }
        }

                public async Task<IActionResult> Dashboard()
        {
            var token = HttpContext.Session.GetString("JWToken");
            var idUser = HttpContext.Session.GetString("IdUser");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(idUser))
            {
                return RedirectToAction("Login", "Account");
            }

            var sellerStatus = await GetSellerStatus(_clientFactory, API_BASE_URL, token, idUser);

            if (sellerStatus == null)
            {
                TempData["Error"] = "Anda belum memiliki toko. Silakan daftar terlebih dahulu.";
                return RedirectToAction("Register", "Seller");
            }

            var viewModel = new SellerDashboardViewModel
            {
                CurrentUser = new UserInfo
                {
                    IdUser = idUser,
                    UserName = HttpContext.Session.GetString("UserName") ?? "User",
                    Email = HttpContext.Session.GetString("Email") ?? ""
                },
                SellerStatus = sellerStatus
            };

            return View(viewModel);
        }

                public async Task<IActionResult> ManageProducts(string search = "")
        {
            var token = HttpContext.Session.GetString("JWToken");
            var idUser = HttpContext.Session.GetString("IdUser");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(idUser))
            {
                return RedirectToAction("Login", "Account");
            }

            var sellerStatus = await GetSellerStatus(_clientFactory, API_BASE_URL, token, idUser);

            if (sellerStatus == null)
            {
                return RedirectToAction("Register", "Seller");
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri(API_BASE_URL);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var viewModel = new ManageProductsViewModel
            {
                CurrentUser = new UserInfo
                {
                    IdUser = idUser,
                    UserName = HttpContext.Session.GetString("UserName") ?? "User",
                    Email = HttpContext.Session.GetString("Email") ?? ""
                },
                SellerStatus = sellerStatus,
                SearchQuery = search
            };

            try
            {
                var productsResponse = await client.GetAsync($"api/Products/seller/{sellerStatus.IdUserSeller}");
                if (productsResponse.IsSuccessStatusCode)
                {
                    var productsJson = await productsResponse.Content.ReadAsStringAsync();
                    var products = JsonSerializer.Deserialize<List<SellerProductDto>>(productsJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (!string.IsNullOrEmpty(search) && search.Length >= 2)
                    {
                        products = products.Where(p =>
                            p.ProductName.Contains(search, StringComparison.OrdinalIgnoreCase)
                        ).ToList();
                    }

                    viewModel.Products = products;
                }

 
                var categoriesResponse = await client.GetAsync("api/Categories");
                if (categoriesResponse.IsSuccessStatusCode)
                {
                    var categoriesJson = await categoriesResponse.Content.ReadAsStringAsync();
                    viewModel.Categories = JsonSerializer.Deserialize<List<CategoryDto>>(categoriesJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Gagal memuat data: {ex.Message}";
            }

            ViewBag.IdUserSeller = sellerStatus.IdUserSeller;
            return View(viewModel);
        }

                [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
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
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/Products", content);

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Produk berhasil ditambahkan" });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = "Gagal menambahkan produk" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Terjadi kesalahan: {ex.Message}" });
            }
        }

                [HttpPost]
        public async Task<IActionResult> UpdateProduct([FromBody] UpdateProductRequest request)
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
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"api/Products/{request.IdProduct}", content);

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Produk berhasil diupdate" });
                }
                else
                {
                    return Json(new { success = false, message = "Gagal mengupdate produk" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Terjadi kesalahan: {ex.Message}" });
            }
        }

                [HttpPost]
        public async Task<IActionResult> DeleteProduct([FromBody] DeleteProductRequest request)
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
                var response = await client.DeleteAsync($"api/Products/{request.IdProduct}");

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Produk berhasil dihapus" });
                }
                else
                {
                    return Json(new { success = false, message = "Gagal menghapus produk" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Terjadi kesalahan: {ex.Message}" });
            }
        }

        public class CreateProductRequest
        {
            public string IdUserSeller { get; set; }
            public string ProductName { get; set; }
            public string ProductDesc { get; set; }
            public decimal? Price { get; set; }
            public decimal? Discount { get; set; }
            public string IdCategory { get; set; }
        }

        public class UpdateProductRequest
        {
            public string IdProduct { get; set; }
            public string ProductName { get; set; }
            public string ProductDesc { get; set; }
            public decimal? Price { get; set; }
            public decimal? Discount { get; set; }
            public string IdCategory { get; set; }
        }

        public class DeleteProductRequest
        {
            public string IdProduct { get; set; }
        }

        private class ApiResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
        }

        private class ErrorResponse
        {
            public string Message { get; set; }
        }
    }
}