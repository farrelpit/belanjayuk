using BelanjaYukAPI.Data;
using BelanjaYukAPI.Helpers;
using BelanjaYukAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace BelanjaYukAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SellerController(ApplicationDbContext context)
        {
            _context = context;
        }

                public class RegisterSellerDto
        {
            public string IdUser { get; set; } = null!; 
            [Required(ErrorMessage = "Nama toko wajib diisi.")]
            [RegularExpression(@"^[a-zA-Z0-9\s\-]{3,40}$", ErrorMessage = "Nama toko hanya boleh huruf, angka, spasi, dan tanda hubung (-).")]
            [StringLength(40, MinimumLength = 3, ErrorMessage = "Nama toko harus 3–40 karakter.")]
            public string StoreName { get; set; } = null!;

            [RegularExpression(@"^(\+628|08)[0-9]{8,11}$", ErrorMessage = "Nomor HP toko tidak valid.")]
            public string? PhoneNumber { get; set; }

            [Required(ErrorMessage = "Deskripsi toko wajib diisi.")]
            [StringLength(2000, MinimumLength = 30, ErrorMessage = "Deskripsi toko minimal 30 karakter dan maksimal 2000 karakter.")]
            public string SellerDesc { get; set; } = null!;

            [Required(ErrorMessage = "Alamat toko wajib diisi.")]
            [MinLength(10, ErrorMessage = "Alamat minimal 10 karakter.")]
            public string Address { get; set; } = null!;

            [Required(ErrorMessage = "Anda harus menyetujui persyaratan sebelum membuat toko.")]
            public bool IsAgree { get; set; }
        }

                [HttpPost("register")]
        public async Task<IActionResult> RegisterSeller([FromBody] RegisterSellerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Data tidak valid" });

            var currentUserId = dto.IdUser;

                        var user = await _context.MsUsers.FirstOrDefaultAsync(u => u.IdUser == currentUserId);
            if (user == null)
                return BadRequest(new { success = false, message = "User tidak ditemukan" });

                        var existingSeller = await _context.MsUserSellers.FirstOrDefaultAsync(s => s.IdUser == currentUserId);
            if (existingSeller != null)
                return BadRequest(new { success = false, message = "Akun ini sudah memiliki toko." });

                        var isStoreNameTaken = await _context.MsUserSellers
                .AnyAsync(s => s.StoreName!.ToLower() == dto.StoreName.ToLower());
            if (isStoreNameTaken)
                return BadRequest(new { success = false, message = "Nama toko sudah digunakan." });

                        var newSeller = new MsUserSeller
            {
                IdUserSeller = await IdGenerator.GenerateIdAsync(_context, "SEL", "MsUserSeller", "IdUserSeller"),
                IdUser = currentUserId,
                StoreName = dto.StoreName,
                PhoneNumber = dto.PhoneNumber,
                SellerDesc = dto.SellerDesc,
                Address = dto.Address,
                Email = user.Email,                 IsActive = true,
                DateIn = DateTime.UtcNow
            };

            _context.MsUserSellers.Add(newSeller);
            await _context.SaveChangesAsync();

                        string storeUrl = dto.StoreName.ToLower().Replace(" ", "-");

            return Ok(new
            {
                success = true,
                message = "Toko berhasil dibuat.",
                storeName = dto.StoreName,
                storeUrl
            });
        }

                [HttpGet("user/{idUser}")]
        public async Task<IActionResult> GetSellerByUserId(string idUser)
        {
            try
            {
                var seller = await _context.MsUserSellers
                    .FirstOrDefaultAsync(s => s.IdUser == idUser && s.IsActive == true);

                if (seller == null)
                {
                    return NotFound(new { success = false, message = "Seller tidak ditemukan" });
                }

                return Ok(new
                {
                    idUserSeller = seller.IdUserSeller,
                    idUser = seller.IdUser,
                    storeName = seller.StoreName,
                    phoneNumber = seller.PhoneNumber,
                    sellerDesc = seller.SellerDesc,
                    address = seller.Address,
                    email = seller.Email,
                    isActive = seller.IsActive,
                    dateIn = seller.DateIn
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }
    }
}
