using BelanjaYukAPI.Data;
using BelanjaYukAPI.Helpers;
using BelanjaYukAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BelanjaYukAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
                [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            if (await _context.MsUsers.AnyAsync(u => u.Email == dto.Email && u.IsActive == true))
                return BadRequest("Email sudah terdaftar.");

   
            if (await _context.MsUsers.AnyAsync(u => u.UserName == dto.UserName && u.IsActive == true))
                return BadRequest("Username sudah digunakan.");


            if (await _context.MsUsers.AnyAsync(u => u.PhoneNumber == dto.PhoneNumber && u.IsActive == true))
                return BadRequest("Nomor HP sudah terdaftar.");

  
            if ((DateTime.Today.Year - dto.BirthDate.Year) < 13)
                return BadRequest("Minimal umur 13 tahun.");


            var user = new MsUser
            {
                IdUser = await IdGenerator.GenerateIdAsync(_context, "USR", "MsUser", "IdUser"),

                FirstName = dto.FirstName,           
                LastName = dto.LastName,
                Email = dto.Email,
                UserName = dto.UserName,
                PhoneNumber = dto.PhoneNumber,
                DOB = dto.BirthDate,
                IdGender = dto.Gender == "Laki-laki"
                    ? (await _context.LtGenders.FirstOrDefaultAsync(g => g.GenderName == "Laki-laki"))?.IdGender
                    : (await _context.LtGenders.FirstOrDefaultAsync(g => g.GenderName == "Perempuan"))?.IdGender,
                DateIn = DateTime.Now,
                IsActive = true
            };

    
            var pw = new MsUserPassword
            {
                IdUserPassword = await IdGenerator.GenerateIdAsync(_context, "PASS", "MsUserPassword", "IdUserPassword"),
                IdUser = user.IdUser,
                PasswordHashed = dto.Password,
                DateIn = DateTime.Now,
                IsActive = true
            };

            _context.MsUsers.Add(user);
            _context.MsUserPasswords.Add(pw);


            if (dto.Address != null)
            {
                var addr = dto.Address;
                var homeAddr = new TrHomeAddress
                {
                    IdHomeAddress = await IdGenerator.GenerateIdAsync(_context, "HADDR", "TrHomeAddress", "IdHomeAddress"),
                    IdUser = user.IdUser,
                    Provinsi = addr.Provinsi,
                    KotaKabupaten = addr.KotaKabupaten,
                    Kecamatan = addr.Kecamatan,
                    KodePos = addr.KodePos,
                    HomeAddressDesc = addr.HomeAddressDesc,
                    IsPrimaryAddress = true,
                    DateIn = DateTime.Now,
                    IsActive = true
                };
                _context.TrHomeAddresses.Add(homeAddr);
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Registrasi berhasil.", userId = user.IdUser });
        }


                [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Email dan password wajib diisi.");

            var user = await _context.MsUsers
                .Include(u => u.UserPassword)
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.IsActive == true);

            if (user == null || user.UserPassword == null)
                return Unauthorized("Kredensial tidak valid.");

            if (dto.Password != user.UserPassword.PasswordHashed)
                return Unauthorized("Kredensial tidak valid.");

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token,
                user = new
                {
                    idUser = user.IdUser,      
                    userName = user.UserName,
                    email = user.Email,
                    firstName = user.FirstName, 
                    lastName = user.LastName
                }
            });

        }


        
        private string GenerateJwtToken(MsUser user)
        {
            var jwtSection = _config.GetSection("Jwt");
            var key = jwtSection.GetValue<string>("Key");
            var issuer = jwtSection.GetValue<string>("Issuer");
            var audience = jwtSection.GetValue<string>("Audience");
            var expireMinutes = jwtSection.GetValue<int>("ExpireMinutes");

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.IdUser),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim("username", user.UserName ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer,
                audience,
                claims,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

        public class RegisterDto : IValidatableObject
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

        public AddressDto? Address { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (BirthDate > DateTime.Today)
                yield return new ValidationResult("Tanggal lahir tidak boleh lebih dari hari ini.");

            if ((DateTime.Today.Year - BirthDate.Year) < 13)
                yield return new ValidationResult("Minimal umur 13 tahun.");

                        if (Address != null)
            {
                bool anyFilled = !string.IsNullOrWhiteSpace(Address.HomeAddressDesc)
                    || !string.IsNullOrWhiteSpace(Address.KodePos)
                    || !string.IsNullOrWhiteSpace(Address.Provinsi)
                    || !string.IsNullOrWhiteSpace(Address.KotaKabupaten)
                    || !string.IsNullOrWhiteSpace(Address.Kecamatan);

                bool allFilled = !string.IsNullOrWhiteSpace(Address.HomeAddressDesc)
                    && !string.IsNullOrWhiteSpace(Address.KodePos)
                    && !string.IsNullOrWhiteSpace(Address.Provinsi)
                    && !string.IsNullOrWhiteSpace(Address.KotaKabupaten)
                    && !string.IsNullOrWhiteSpace(Address.Kecamatan);

                if (anyFilled && !allFilled)
                    yield return new ValidationResult(
                        "Jika salah satu field alamat diisi, semua field alamat wajib diisi.",
                        new[] { nameof(Address) }
                    );
            }
        }
    }

    public class AddressDto
    {
        public string? HomeAddressDesc { get; set; }

        [RegularExpression(@"^\d{5}$", ErrorMessage = "Kode pos tidak valid.")]
        public string? KodePos { get; set; }

        public string? Provinsi { get; set; }
        public string? KotaKabupaten { get; set; }
        public string? Kecamatan { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
