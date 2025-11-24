using BelanjaYuk.Frontend.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BelanjaYuk.Frontend.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private const string API_BASE_URL = "https://localhost:7169/";

        public HomeController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }
        public async Task<IActionResult> Index(string category = "all", string search = "")
        {
            var token = HttpContext.Session.GetString("JWToken");
            var userName = HttpContext.Session.GetString("UserName");
            var email = HttpContext.Session.GetString("Email");
            var idUser = HttpContext.Session.GetString("IdUser"); 

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Account");
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri(API_BASE_URL);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var model = new DashboardViewModel
            {
                CurrentUser = new UserInfo
                {
                    UserName = userName,
                    Email = email
                },
                SelectedCategory = category,
                SearchQuery = search
            };

            try
            {
                var categoriesResponse = await client.GetAsync("api/Categories");
                if (categoriesResponse.IsSuccessStatusCode)
                {
                    var categoriesJson = await categoriesResponse.Content.ReadAsStringAsync();
                    model.Categories = JsonSerializer.Deserialize<List<CategoryDto>>(categoriesJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                string productEndpoint = "api/Products";
                if (!string.IsNullOrEmpty(category) && category != "all")
                {
                    productEndpoint = $"api/Products/category/{category}";
                }

                var productsResponse = await client.GetAsync(productEndpoint);
                if (productsResponse.IsSuccessStatusCode)
                {
                    var productsJson = await productsResponse.Content.ReadAsStringAsync();
                    var products = JsonSerializer.Deserialize<List<ProductDto>>(productsJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (!string.IsNullOrEmpty(search))
                    {
                        products = products.Where(p =>
                            p.ProductName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                            (p.ProductDesc != null && p.ProductDesc.Contains(search, StringComparison.OrdinalIgnoreCase))
                        ).ToList();
                    }

                    model.Products = products;
                }

                if (!string.IsNullOrEmpty(idUser))
                {
                    model.SellerStatus = await SellerController.GetSellerStatus(_clientFactory, API_BASE_URL, token, idUser);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Gagal memuat data: {ex.Message}";
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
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

                var response = await client.PostAsync("api/Cart", content);

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Produk berhasil ditambahkan ke keranjang!" });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = $"Gagal menambahkan ke keranjang: {error}" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrentUser()
        {
            var token = HttpContext.Session.GetString("JWToken");
            var email = HttpContext.Session.GetString("Email");

            if (string.IsNullOrEmpty(token))
            {
                return Json(new { success = false, message = "Not logged in" });
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri(API_BASE_URL);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var usersResponse = await client.GetAsync("api/Users");
                if (usersResponse.IsSuccessStatusCode)
                {
                    var usersJson = await usersResponse.Content.ReadAsStringAsync();
                    var users = JsonSerializer.Deserialize<List<UserInfo>>(usersJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    var currentUser = users.FirstOrDefault(u => u.Email == email);

                    if (currentUser != null)
                    {
                        return Json(new { success = true, user = currentUser });
                    }
                }

                return Json(new { success = false, message = "User not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}