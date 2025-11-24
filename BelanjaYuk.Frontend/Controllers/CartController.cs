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
    public class CartController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private const string API_BASE_URL = "https://localhost:7169/";

        public CartController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

                public async Task<IActionResult> Index()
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

            var model = new CartViewModel();

            try
            {
                var cartResponse = await client.GetAsync($"api/Cart/user/{idUser}");
                if (cartResponse.IsSuccessStatusCode)
                {
                    var cartJson = await cartResponse.Content.ReadAsStringAsync();
                    model.CartItems = JsonSerializer.Deserialize<List<CartItemDto>>(cartJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CartItemDto>();
                }

                var paymentResponse = await client.GetAsync("api/Payments");
                if (paymentResponse.IsSuccessStatusCode)
                {
                    var paymentJson = await paymentResponse.Content.ReadAsStringAsync();
                    model.PaymentMethods = JsonSerializer.Deserialize<List<PaymentMethodDto>>(paymentJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<PaymentMethodDto>();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Gagal memuat keranjang: {ex.Message}";
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity([FromBody] UpdateCartQuantityRequest request)
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
            {
                return Json(new { success = false, message = "Anda harus login terlebih dahulu" });
            }

            if (request.Qty < 1 || request.Qty > 99)
            {
                return Json(new { success = false, message = "Jumlah harus antara 1-99" });
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri(API_BASE_URL);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var updateData = new { qty = request.Qty };
                var updateJson = JsonSerializer.Serialize(updateData);
                var content = new StringContent(updateJson, Encoding.UTF8, "application/json");

                Console.WriteLine($"[UpdateQuantity] Updating cart {request.IdBuyerCart} to Qty: {request.Qty}");

                var response = await client.PutAsync($"api/Cart/quantity/{request.IdBuyerCart}", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[UpdateQuantity] API Error: {error}");
                    return Json(new { success = false, message = $"Gagal memperbarui: {error}" });
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[UpdateQuantity] Response: {responseJson}");

                var updatedCart = JsonSerializer.Deserialize<CartApiResponseDto>(responseJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (updatedCart?.Product != null)
                {
   
                    decimal priceBeforeDiscount = updatedCart.Product.Price ?? 0;
                    decimal discountPerUnit = updatedCart.Product.Discount ?? 0;
                    decimal priceAfterDiscount = priceBeforeDiscount - discountPerUnit;
                    decimal newSubtotal = priceAfterDiscount * request.Qty;

                    Console.WriteLine($"[UpdateQuantity] Success - Subtotal: {newSubtotal}");

                    return Json(new
                    {
                        success = true,
                        message = "Jumlah berhasil diperbarui",
                        newSubtotal = newSubtotal,
                        newQty = request.Qty
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "Jumlah berhasil diperbarui",
                    reload = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateQuantity] Exception: {ex.Message}");
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }
                [HttpPost]
        public async Task<IActionResult> RemoveItem([FromBody] RemoveCartRequest request)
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
                var cartId = request.IdBuyerCart ?? request.CartId;

                var response = await client.DeleteAsync($"api/Cart/{cartId}");

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Produk berhasil dihapus dari keranjang" });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = $"Gagal menghapus: {error}" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

                [HttpPost]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            var token = HttpContext.Session.GetString("JWToken");
            var idUser = HttpContext.Session.GetString("IdUser");
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(idUser))
            {
                return Json(new { success = false, message = "Anda harus login terlebih dahulu" });
            }

            if (string.IsNullOrEmpty(request.IdPayment))
            {
                return Json(new { success = false, message = "Pilih metode pembayaran terlebih dahulu" });
            }
            if (request.Items == null || !request.Items.Any())
            {
                return Json(new { success = false, message = "Keranjang kosong" });
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri(API_BASE_URL);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
   
                var transaction = new
                {
                    IdUser = idUser,
                    IdPayment = request.IdPayment,
                    FinalPrice = request.FinalPrice,
                    TransactionDetails = request.Items.Select(item => new
                    {
                        IdProduct = item.IdProduct,
                        Qty = item.Qty,
                        PriceOfProduct = item.PriceOfProduct,
                        DiscountProduct = item.DiscountProduct
                    }).ToList()
                };

                var json = JsonSerializer.Serialize(transaction);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                Console.WriteLine($"[Checkout] Sending transaction: {json}");

                var response = await client.PostAsync("api/Transactions", content);

                if (response.IsSuccessStatusCode)
                {
                    var cartResponse = await client.GetAsync($"api/Cart/user/{idUser}");
                    if (cartResponse.IsSuccessStatusCode)
                    {
                        var cartJson = await cartResponse.Content.ReadAsStringAsync();
                        var cartItems = JsonSerializer.Deserialize<List<CartItemDto>>(cartJson,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        foreach (var item in cartItems ?? new List<CartItemDto>())
                        {
                            await client.DeleteAsync($"api/Cart/{item.IdBuyerCart}");
                        }
                    }

                    return Json(new
                    {
                        success = true,
                        message = "Pembelian berhasil! Pesanan Anda sedang diproses.",
                        redirectUrl = Url.Action("Index", "History")
                    });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[Checkout] API Error: {error}");
                    return Json(new { success = false, message = $"Gagal checkout: {error}" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Checkout] Exception: {ex.Message}");
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }
                [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var token = HttpContext.Session.GetString("JWToken");
            var idUser = HttpContext.Session.GetString("IdUser");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(idUser))
            {
                return Json(new { count = 0 });
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri(API_BASE_URL);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await client.GetAsync($"api/Cart/user/{idUser}");
                if (response.IsSuccessStatusCode)
                {
                    var cartJson = await response.Content.ReadAsStringAsync();
                    var cartItems = JsonSerializer.Deserialize<List<CartItemDto>>(cartJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    var totalItems = cartItems?.Sum(c => c.Qty ?? 0) ?? 0;
                    return Json(new { count = totalItems });
                }

                return Json(new { count = 0 });
            }
            catch
            {
                return Json(new { count = 0 });
            }
        }
    }

    public class UpdateCartQuantityRequest
    {
        public string IdBuyerCart { get; set; }
        public int Qty { get; set; }
    }

    public class RemoveCartRequest
    {
        public string IdBuyerCart { get; set; }
        public string CartId { get; set; }
    }

    public class CheckoutRequest
    {
        public string IdPayment { get; set; }
        public decimal FinalPrice { get; set; }
        public List<CheckoutItem> Items { get; set; }
    }

    public class CheckoutItem
    {
        public string IdProduct { get; set; }
        public int Qty { get; set; }
        public decimal PriceOfProduct { get; set; }
        public decimal DiscountProduct { get; set; }
    }
}