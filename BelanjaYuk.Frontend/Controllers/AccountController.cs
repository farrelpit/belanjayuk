using BelanjaYuk.Frontend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BelanjaYuk.Frontend.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public AccountController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

                [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
    
                var errors = new List<string>();
                foreach (var modelState in ModelState.Values)
                {
                    foreach (var error in modelState.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }

                TempData["DebugErrors"] = string.Join(" • ", errors);
                return View(model);
            }

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7169/");

            var json = JsonSerializer.Serialize(model, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync("api/auth/register", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Registrasi berhasil! Silakan login dengan akun Anda.";
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    string errorMessage = "Registrasi gagal";

                    try
                    {
                        using var doc = JsonDocument.Parse(responseBody);
                        var root = doc.RootElement;

                        if (root.TryGetProperty("message", out var messageElement))
                        {
                            errorMessage = messageElement.GetString() ?? errorMessage;
                        }
                        else if (root.TryGetProperty("errors", out var errorsElement))
                        {
                            var errorList = new List<string>();
                            foreach (var error in errorsElement.EnumerateObject())
                            {
                                if (error.Value.ValueKind == JsonValueKind.Array)
                                {
                                    foreach (var msg in error.Value.EnumerateArray())
                                    {
                                        errorList.Add($"{error.Name}: {msg.GetString()}");
                                    }
                                }
                                else
                                {
                                    errorList.Add($"{error.Name}: {error.Value.GetString()}");
                                }
                            }
                            errorMessage = string.Join(" • ", errorList);
                        }
                    }
                    catch
                    {
       
                        errorMessage = responseBody.Length > 200
                            ? responseBody.Substring(0, 200) + "..."
                            : responseBody;
                    }

                    TempData["DebugStatusCode"] = (int)response.StatusCode;
                    TempData["DebugErrors"] = errorMessage;

                    ModelState.AddModelError(string.Empty, errorMessage);
                    return View(model);
                }
            }
            catch (HttpRequestException ex)
            {
                TempData["DebugException"] = $"Network Error: {ex.Message}";
                TempData["DebugErrors"] = "Tidak dapat terhubung ke server. Pastikan API berjalan.";
                ModelState.AddModelError(string.Empty, "Tidak dapat terhubung ke server");
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["DebugException"] = $"{ex.GetType().Name}: {ex.Message}";
                TempData["DebugErrors"] = "Terjadi kesalahan sistem. Silakan coba lagi.";
                ModelState.AddModelError(string.Empty, $"Error: {ex.Message}");
                return View(model);
            }
        }

                [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _clientFactory.CreateClient();
            var json = JsonSerializer.Serialize(new
            {
                email = model.Email,
                password = model.Password
            });
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            client.BaseAddress = new Uri("https://localhost:7169/");

            try
            {
                var response = await client.PostAsync("api/auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseContent);
                    var root = doc.RootElement;

                    var token = root.GetProperty("token").GetString();
                    var user = root.GetProperty("user");
                    var idUser = user.GetProperty("idUser").GetString();
                    var userName = user.GetProperty("userName").GetString();
                    var email = user.GetProperty("email").GetString();

                    HttpContext.Session.SetString("JWToken", token ?? "");
                    HttpContext.Session.SetString("IdUser", idUser ?? "");
                    HttpContext.Session.SetString("UserName", userName ?? "");
                    HttpContext.Session.SetString("Email", email ?? "");

                    return RedirectToAction("Index", "Home");
                }

                var error = await response.Content.ReadAsStringAsync();

                
                string errorMessage = "Login gagal. Periksa email dan password Anda.";
                try
                {
                    using var doc = JsonDocument.Parse(error);
                    if (doc.RootElement.TryGetProperty("message", out var msgElement))
                    {
                        errorMessage = msgElement.GetString() ?? errorMessage;
                    }
                }
                catch { }

                ModelState.AddModelError(string.Empty, errorMessage);
                return View(model);
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat terhubung ke server");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error: {ex.Message}");
                return View(model);
            }
        }
    }
}