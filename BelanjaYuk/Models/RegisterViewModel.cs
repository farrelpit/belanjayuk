using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Email atau nomor HP wajib diisi.")]
        public string EmailOrPhone { get; set; }

        [Required(ErrorMessage = "Kata sandi wajib diisi.")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
