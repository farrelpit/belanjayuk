using System;
using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.Frontend.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Nama depan wajib diisi.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Nama depan hanya boleh huruf dan spasi.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Nama belakang wajib diisi.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Nama belakang hanya boleh huruf dan spasi.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Username wajib diisi.")]
        [RegularExpression(@"^[a-z0-9_]{5,30}$", ErrorMessage = "Gunakan huruf kecil, angka, dan underscore (5–30 karakter).")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email wajib diisi.")]
        [EmailAddress(ErrorMessage = "Format email tidak valid.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Nomor HP wajib diisi.")]
        [RegularExpression(@"^(\+628|08)[0-9]{8,11}$", ErrorMessage = "Nomor HP tidak valid.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Kata sandi wajib diisi.")]
        [MinLength(8, ErrorMessage = "Kata sandi minimal 8 karakter.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$", ErrorMessage = "Kata sandi harus mengandung huruf besar, kecil, dan angka.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Konfirmasi sandi wajib diisi.")]
        [Compare("Password", ErrorMessage = "Kata sandi tidak sama.")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Tanggal lahir wajib diisi.")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Jenis kelamin wajib diisi.")]
        [RegularExpression(@"^(Laki-laki|Perempuan)$", ErrorMessage = "Jenis kelamin harus Laki-laki atau Perempuan.")]
        public string Gender { get; set; }

        
        public AddressViewModel? Address { get; set; }
    }

    public class AddressViewModel
    {
        [MinLength(10, ErrorMessage = "Alamat minimal 10 karakter.")]
        public string? HomeAddressDesc { get; set; }

        [RegularExpression(@"^\d{5}$", ErrorMessage = "Kode pos tidak valid.")]
        public string? KodePos { get; set; }

        public string? Provinsi { get; set; }
        public string? KotaKabupaten { get; set; }
        public string? Kecamatan { get; set; }
    }
}
