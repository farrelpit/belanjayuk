using BelanjaYuk.Models;
using Microsoft.AspNetCore.Mvc;

namespace BelanjaYuk.Controllers
{
    public class AuthController : Controller
    {
        // Dummy user untuk contoh awal
        private string dummyEmail = "contoh@mail.com";
        private string dummyPhone = "08123456789";
        private string dummyPassword = "123456";

        [HttpGet]
        public ActionResult Login()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public ActionResult Login(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Validasi email/HP
            if (model.EmailOrPhone != dummyEmail && model.EmailOrPhone != dummyPhone)
            {
                ModelState.AddModelError("", "Email atau nomor HP tidak terdaftar.");
                return View(model);
            }

            // Validasi password
            if (model.Password != dummyPassword)
            {
                ModelState.AddModelError("", "Kata sandi salah.");
                return View(model);
            }

            // Simulasi login sukses
            Session["User"] = model.EmailOrPhone;

            return RedirectToAction("Index", "Home");
        }
    }
}
