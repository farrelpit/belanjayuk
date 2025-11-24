using BelanjaYukAPI.Data;
using BelanjaYukAPI.Helpers;
using BelanjaYukAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BelanjaYukAPI.Controllers
{
        [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LtCategory>>> GetCategories()
        {
            return await _context.LtCategories
                .Where(c => c.IsActive == true)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LtCategory>> GetCategory(string id)
        {
            var category = await _context.LtCategories.FindAsync(id);

            if (category == null || category.IsActive != true)
            {
                return NotFound();
            }

            return category;
        }

        [HttpPost]
        public async Task<ActionResult<LtCategory>> PostCategory(LtCategory category)
        {
            category.IdCategory = await IdGenerator.GenerateIdAsync(_context, "CAT", "LtCategory", "IdCategory");

            category.DateIn = DateTime.Now;
            category.IsActive = true;

            _context.LtCategories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategory), new { id = category.IdCategory }, category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(string id, LtCategory category)
        {
            if (id != category.IdCategory)
            {
                return BadRequest();
            }

            category.DateUp = DateTime.Now;
            _context.Entry(category).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(string id)
        {
            var category = await _context.LtCategories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            category.IsActive = false;
            category.DateUp = DateTime.Now;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CategoryExists(string id)
        {
            return _context.LtCategories.Any(e => e.IdCategory == id);
        }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetProducts()
        {
            var products = await _context.MsProducts
                .Where(p => p.IsActive == true)
                .Select(p => new
                {
                    p.IdProduct,
                    p.ProductName,
                    p.ProductDesc,
                    p.Price,
                    p.Discount,
                    FinalPrice = p.Price - (p.Discount ?? 0),
                    p.IdCategory,
                    CategoryName = p.Category.CategoryName,
                    FirstImage = _context.TrProductImages
                        .Where(img => img.IdProduct == p.IdProduct && img.IsActive == true)
                        .OrderBy(img => img.IdProductImages)
                        .Select(img => img.ProductImage)
                        .FirstOrDefault(),
                    Rating = _context.TrBuyerTransactionDetails
                        .Where(td => td.IdProduct == p.IdProduct && td.Rating != null && td.IsActive == true)
                        .Average(td => (decimal?)td.Rating) ?? 0m,
                    ReviewCount = _context.TrBuyerTransactionDetails
                        .Count(td => td.IdProduct == p.IdProduct && td.Rating != null && td.IsActive == true),
                    TotalSold = _context.TrBuyerTransactionDetails
                        .Where(td => td.IdProduct == p.IdProduct && td.IsActive == true)
                        .Sum(td => (int?)td.Qty) ?? 0,
                    p.IsActive
                })
                .ToListAsync();

            return Ok(products);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetProduct(string id)
        {
            var product = await _context.MsProducts
                .Include(p => p.Category)
                .Include(p => p.UserSeller)
                .Include(p => p.ProductImages)
                .Where(p => p.IdProduct == id && p.IsActive == true)
                .Select(p => new
                {
                    p.IdProduct,
                    p.ProductName,
                    p.ProductDesc,
                    p.Price,
                    p.Discount,
                    p.IdCategory,
                    Category = p.Category,
                    UserSeller = p.UserSeller,
                    ProductImages = p.ProductImages,
                                        Rating = _context.TrBuyerTransactionDetails
                        .Where(td => td.IdProduct == p.IdProduct && td.Rating != null && td.IsActive == true)
                        .Average(td => (decimal?)td.Rating) ?? 0m,
                                        ReviewCount = _context.TrBuyerTransactionDetails
                        .Count(td => td.IdProduct == p.IdProduct && td.Rating != null && td.IsActive == true),
                                        TotalSold = _context.TrBuyerTransactionDetails
                        .Where(td => td.IdProduct == p.IdProduct && td.IsActive == true)
                        .Sum(td => (int?)td.Qty) ?? 0
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }
        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetProductsByCategory(string categoryId)
        {
            var products = await _context.MsProducts
                .Where(p => p.IdCategory == categoryId && p.IsActive == true)
                .Select(p => new
                {
                    p.IdProduct,
                    p.ProductName,
                    p.ProductDesc,
                    p.Price,
                    p.Discount,
                    FinalPrice = p.Price - (p.Discount ?? 0),
                    p.IdCategory,
                    CategoryName = p.Category.CategoryName,
                    FirstImage = _context.TrProductImages
                        .Where(img => img.IdProduct == p.IdProduct && img.IsActive == true)
                        .OrderBy(img => img.IdProductImages)
                        .Select(img => img.ProductImage)
                        .FirstOrDefault(),
                    Rating = _context.TrBuyerTransactionDetails
                        .Where(td => td.IdProduct == p.IdProduct && td.Rating != null && td.IsActive == true)
                        .Average(td => (decimal?)td.Rating) ?? 0m,
                    ReviewCount = _context.TrBuyerTransactionDetails
                        .Count(td => td.IdProduct == p.IdProduct && td.Rating != null && td.IsActive == true),
                    TotalSold = _context.TrBuyerTransactionDetails
                        .Where(td => td.IdProduct == p.IdProduct && td.IsActive == true)
                        .Sum(td => (int?)td.Qty) ?? 0,
                    p.IsActive
                })
                .ToListAsync();

            return Ok(products);
        }
        [HttpGet("seller/{sellerId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetProductsBySeller(string sellerId)
        {
            var products = await _context.MsProducts
                .Include(p => p.Category)
                .Include(p => p.UserSeller)
                .Include(p => p.ProductImages)
                .Where(p => p.IdUserSeller == sellerId && p.IsActive == true)
                .Select(p => new
                {
                    p.IdProduct,
                    p.ProductName,
                    p.ProductDesc,
                    p.Price,
                    p.Discount,
                    p.IdCategory,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "Tanpa Kategori",
                    FirstImage = p.ProductImages.Any()
                        ? p.ProductImages.OrderBy(i => i.DateIn).First().ProductImage
                        : "/images/default-product.jpg",
                    p.IsActive,
                    p.DateIn,
                                        Rating = _context.TrBuyerTransactionDetails
                        .Where(td => td.IdProduct == p.IdProduct && td.Rating != null && td.IsActive == true)
                        .Average(td => (decimal?)td.Rating) ?? 0m,
                                        ReviewCount = _context.TrBuyerTransactionDetails
                        .Count(td => td.IdProduct == p.IdProduct && td.Rating != null && td.IsActive == true),
                                        TotalSold = _context.TrBuyerTransactionDetails
                        .Where(td => td.IdProduct == p.IdProduct && td.IsActive == true)
                        .Sum(td => (int?)td.Qty) ?? 0
                })
                .ToListAsync();

            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> PostProduct([FromBody] CreateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Data tidak valid" });

            try
            {
                if (dto.Discount.HasValue && dto.Price.HasValue && dto.Discount.Value > dto.Price.Value)
                {
                    return BadRequest(new { success = false, message = "Diskon tidak boleh lebih besar dari harga produk" });
                }

                if (dto.Price.HasValue && dto.Price.Value < 0)
                {
                    return BadRequest(new { success = false, message = "Harga tidak boleh negatif" });
                }

                if (dto.Discount.HasValue && dto.Discount.Value < 0)
                {
                    return BadRequest(new { success = false, message = "Diskon tidak boleh negatif" });
                }

                                var categoryExists = await _context.LtCategories.AnyAsync(c => c.IdCategory == dto.IdCategory && c.IsActive == true);
                if (!categoryExists)
                    return BadRequest(new { success = false, message = "Kategori tidak ditemukan" });

                var product = new MsProduct
                {
                    IdProduct = await IdGenerator.GenerateIdAsync(_context, "PRD", "MsProduct", "IdProduct"),
                    IdUserSeller = dto.IdUserSeller,
                    ProductName = dto.ProductName,
                    ProductDesc = dto.ProductDesc,
                    Price = dto.Price,
                    Discount = dto.Discount,
                    IdCategory = dto.IdCategory,
                    IsActive = true,
                    DateIn = DateTime.Now
                };

                _context.MsProducts.Add(product);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Produk berhasil ditambahkan",
                    idProduct = product.IdProduct
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(string id, [FromBody] UpdateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Data tidak valid" });

            try
            {
                                if (dto.Discount.HasValue && dto.Price.HasValue && dto.Discount.Value > dto.Price.Value)
                {
                    return BadRequest(new { success = false, message = "Diskon tidak boleh lebih besar dari harga produk" });
                }

                                if (dto.Price.HasValue && dto.Price.Value < 0)
                {
                    return BadRequest(new { success = false, message = "Harga tidak boleh negatif" });
                }

                if (dto.Discount.HasValue && dto.Discount.Value < 0)
                {
                    return BadRequest(new { success = false, message = "Diskon tidak boleh negatif" });
                }

                var product = await _context.MsProducts.FindAsync(id);

                if (product == null)
                    return NotFound(new { success = false, message = "Produk tidak ditemukan" });

                product.ProductName = dto.ProductName;
                product.ProductDesc = dto.ProductDesc;
                product.Price = dto.Price;
                product.Discount = dto.Discount;
                product.IdCategory = dto.IdCategory;
                product.DateUp = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Produk berhasil diupdate" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            try
            {
                var product = await _context.MsProducts.FindAsync(id);
                if (product == null)
                    return NotFound(new { success = false, message = "Produk tidak ditemukan" });

                product.IsActive = false;
                product.DateUp = DateTime.Now;
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Produk berhasil dihapus" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        public class CreateProductDto
        {
            public string IdUserSeller { get; set; }
            public string ProductName { get; set; }
            public string ProductDesc { get; set; }
            public decimal? Price { get; set; }
            public decimal? Discount { get; set; }
            public string IdCategory { get; set; }
        }

        public class UpdateProductDto
        {
            public string ProductName { get; set; }
            public string ProductDesc { get; set; }
            public decimal? Price { get; set; }
            public decimal? Discount { get; set; }
            public string IdCategory { get; set; }
        }

        [HttpPost("upload-image/{idProduct}")]
        public async Task<IActionResult> UploadProductImage(string idProduct, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { success = false, message = "No file uploaded" });

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return BadRequest(new { success = false, message = "Invalid file type. Allowed: JPG, PNG, GIF, WEBP" });

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest(new { success = false, message = "File too large. Max 5MB" });

            try
            {
                var product = await _context.MsProducts.FindAsync(idProduct);
                if (product == null)
                    return NotFound(new { success = false, message = "Product not found" });

                var imageId = await IdGenerator.GenerateIdAsync(_context, "IMG", "TrProductImages", "IdProductImages");

                var fileName = $"{imageId}_{idProduct}{extension}";
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var imageUrl = $"/images/products/{fileName}";

                var userId = User.FindFirst("sub")?.Value ?? "SYSTEM";

                var productImage = new TrProductImages
                {
                    IdProductImages = imageId,
                    IdProduct = idProduct,
                    ProductImage = imageUrl,
                    DateIn = DateTime.Now,
                    UserIn = userId,
                    IsActive = true
                };

                _context.TrProductImages.Add(productImage);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    imageUrl = imageUrl,
                    imageId = imageId,
                    message = "Image uploaded successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Upload failed: {ex.Message}" });
            }
        }

        [HttpGet("{idProduct}/images")]
        public async Task<ActionResult<IEnumerable<TrProductImages>>> GetProductImages(string idProduct)
        {
            var images = await _context.TrProductImages
                .Where(img => img.IdProduct == idProduct && img.IsActive == true)
                .OrderByDescending(img => img.DateIn)
                .ToListAsync();

            return Ok(images);
        }

        [HttpGet("{idProduct}/primary-image")]
        public async Task<ActionResult<TrProductImages>> GetPrimaryImage(string idProduct)
        {
            var image = await _context.TrProductImages
                .Where(img => img.IdProduct == idProduct && img.IsActive == true)
                .OrderBy(img => img.DateIn)
                .FirstOrDefaultAsync();

            if (image == null)
                return NotFound(new { success = false, message = "No image found for this product" });

            return Ok(image);
        }

        [HttpDelete("delete-image/{idProductImages}")]
        public async Task<IActionResult> DeleteProductImage(string idProductImages)
        {
            try
            {
                var image = await _context.TrProductImages.FindAsync(idProductImages);

                if (image == null)
                    return NotFound(new { success = false, message = "Image not found" });

                var fileName = Path.GetFileName(image.ProductImage);
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
                var filePath = Path.Combine(folderPath, fileName);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                var userId = User.FindFirst("sub")?.Value ?? "SYSTEM";

                image.IsActive = false;
                image.DateUp = DateTime.Now;
                image.UserUp = userId;
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Image deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Delete failed: {ex.Message}" });
            }
        }

        [HttpPost("upload-images/{idProduct}")]
        public async Task<IActionResult> UploadMultipleImages(string idProduct, [FromForm] List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
                return BadRequest(new { success = false, message = "No files uploaded" });

            var uploadedImages = new List<object>();
            var errors = new List<string>();

            foreach (var file in files)
            {
                try
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(extension))
                    {
                        errors.Add($"{file.FileName}: Invalid file type");
                        continue;
                    }

                    if (file.Length > 5 * 1024 * 1024)
                    {
                        errors.Add($"{file.FileName}: File too large (max 5MB)");
                        continue;
                    }

                    var imageId = await IdGenerator.GenerateIdAsync(_context, "IMG", "TrProductImages", "IdProductImages");

                    var fileName = $"{imageId}_{idProduct}{extension}";
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var imageUrl = $"/images/products/{fileName}";

                    var productImage = new TrProductImages
                    {
                        IdProductImages = imageId,
                        IdProduct = idProduct,
                        ProductImage = imageUrl,
                        DateIn = DateTime.Now,
                        UserIn = User.FindFirst("sub")?.Value ?? "SYSTEM",
                        IsActive = true
                    };

                    _context.TrProductImages.Add(productImage);
                    uploadedImages.Add(new { imageId, imageUrl, fileName = file.FileName });
                }
                catch (Exception ex)
                {
                    errors.Add($"{file.FileName}: {ex.Message}");
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = uploadedImages.Count > 0,
                uploadedCount = uploadedImages.Count,
                images = uploadedImages,
                errors = errors.Count > 0 ? errors : null,
                message = $"Uploaded {uploadedImages.Count} of {files.Count} files"
            });
        }

    }
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MsUser>>> GetUsers()
        {
            return await _context.MsUsers
                .Include(u => u.Gender)
                .Where(u => u.IsActive == true)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MsUser>> GetUser(string id)
        {
            var user = await _context.MsUsers
                .Include(u => u.Gender)
                .Include(u => u.UserSeller)
                .Include(u => u.HomeAddresses)
                .FirstOrDefaultAsync(u => u.IdUser == id);

            if (user == null || user.IsActive != true)
            {
                return NotFound();
            }

            return user;
        }

        [HttpPost]
        public async Task<ActionResult<MsUser>> PostUser(MsUser user)
        {
            user.IdUser = await IdGenerator.GenerateIdAsync(_context, "USR", "MsUser", "IdUser");
            user.DateIn = DateTime.Now;
            user.IsActive = true;

            _context.MsUsers.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.IdUser }, user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(string id, MsUser user)
        {
            if (id != user.IdUser)
            {
                return BadRequest();
            }

            user.DateUp = DateTime.Now;
            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _context.MsUsers.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.IsActive = false;
            user.DateUp = DateTime.Now;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserExists(string id)
        {
            return _context.MsUsers.Any(e => e.IdUser == id);
        }
    }

        [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("item/{id}")]
        public async Task<ActionResult<TrBuyerCart>> GetCartItemById(string id)
        {
            var cart = await _context.TrBuyerCarts
                .Include(c => c.Product)
                    .ThenInclude(p => p.ProductImages)
                .Include(c => c.Product)
                    .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(c => c.IdBuyerCart == id && c.IsActive == true);

            if (cart == null)
            {
                return NotFound();
            }

            return Ok(cart);
        }

        [HttpPut("quantity/{id}")]
        public async Task<ActionResult<TrBuyerCart>> UpdateQuantity(string id, [FromBody] UpdateQuantityDto dto)
        {
            var cart = await _context.TrBuyerCarts
                .Include(c => c.Product)
                    .ThenInclude(p => p.ProductImages)
                .FirstOrDefaultAsync(c => c.IdBuyerCart == id && c.IsActive == true);

            if (cart == null)
            {
                return NotFound("Cart item not found");
            }

            if (dto.Qty < 1 || dto.Qty > 99)
            {
                return BadRequest("Quantity must be between 1 and 99");
            }

            cart.Qty = dto.Qty;
            cart.DateUp = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(cart);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<TrBuyerCart>>> GetUserCart(string userId)
        {
            return await _context.TrBuyerCarts
                .Include(c => c.Product)
                    .ThenInclude(p => p.Category)
                .Include(c => c.Product)
                    .ThenInclude(p => p.ProductImages)
                .Where(c => c.IdUser == userId && c.IsActive == true)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<TrBuyerCart>> AddToCart(TrBuyerCart cart)
        {
            var existingCart = await _context.TrBuyerCarts
                .FirstOrDefaultAsync(c => c.IdUser == cart.IdUser
                    && c.IdProduct == cart.IdProduct
                    && c.IsActive == true);

            if (existingCart != null)
            {
                existingCart.Qty += cart.Qty;
                existingCart.DateUp = DateTime.Now;
                await _context.SaveChangesAsync();
                return Ok(existingCart);
            }

            cart.IdBuyerCart = await IdGenerator.GenerateIdAsync(_context, "CRT", "TrBuyerCart", "IdBuyerCart");
            cart.DateIn = DateTime.Now;
            cart.IsActive = true;

            _context.TrBuyerCarts.Add(cart);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserCart), new { userId = cart.IdUser }, cart);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCart(string id, TrBuyerCart cart)
        {
            if (id != cart.IdBuyerCart)
            {
                return BadRequest();
            }

            cart.DateUp = DateTime.Now;
            _context.Entry(cart).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromCart(string id)
        {
            var cart = await _context.TrBuyerCarts.FindAsync(id);
            if (cart == null)
            {
                return NotFound();
            }

            cart.IsActive = false;
            cart.DateUp = DateTime.Now;
            await _context.SaveChangesAsync();

            return NoContent();
        }

                public class UpdateQuantityDto
        {
            public int Qty { get; set; }
        }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TransactionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<TrBuyerTransaction>>> GetUserTransactions(string userId)
        {
            return await _context.TrBuyerTransactions
                .Include(t => t.Payment)
                .Include(t => t.TransactionDetails)
                    .ThenInclude(td => td.Product)
                .Where(t => t.IdUser == userId && t.IsActive == true)
                .OrderByDescending(t => t.DateIn)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TrBuyerTransaction>> GetTransaction(string id)
        {
            var transaction = await _context.TrBuyerTransactions
                .Include(t => t.Payment)
                .Include(t => t.User)
                .Include(t => t.TransactionDetails)
                    .ThenInclude(td => td.Product)
                        .ThenInclude(p => p.ProductImages)
                .FirstOrDefaultAsync(t => t.IdBuyerTransaction == id);

            if (transaction == null || transaction.IsActive != true)
            {
                return NotFound();
            }

            return transaction;
        }

        [HttpPost]
        public async Task<ActionResult<TrBuyerTransaction>> CreateTransaction(CreateTransactionDto dto)
        {
            var transactionId = await IdGenerator.GenerateIdAsync(_context, "TRX", "TrBuyerTransaction", "IdBuyerTransaction");

            var firstDetailId = await IdGenerator.GenerateIdAsync(_context, "DTL", "TrBuyerTransactionDetail", "IdBuyerTransactionDetail");

            var detailNumber = int.Parse(firstDetailId.Substring(3));

            var transaction = new TrBuyerTransaction
            {
                IdBuyerTransaction = transactionId,
                IdUser = dto.IdUser,
                IdPayment = dto.IdPayment,
                FinalPrice = dto.FinalPrice,
                DateIn = DateTime.Now,
                IsActive = true,
                TransactionDetails = new List<TrBuyerTransactionDetail>()
            };

            for (int i = 0; i < dto.TransactionDetails.Count; i++)
            {
                var d = dto.TransactionDetails[i];
                var detailId = $"DTL{(detailNumber + i):D3}";

                transaction.TransactionDetails.Add(new TrBuyerTransactionDetail
                {
                    IdBuyerTransactionDetail = detailId,
                    IdBuyerTransaction = transactionId,
                    IdProduct = d.IdProduct,
                    Qty = d.Qty,
                    PriceOfProduct = d.PriceOfProduct,
                    DiscountProduct = d.DiscountProduct,
                    DateIn = DateTime.Now,
                    IsActive = true
                });
            }

            _context.TrBuyerTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTransaction), new { id = transaction.IdBuyerTransaction }, transaction);
        }
        [HttpPut("{id}/rating")]
        public async Task<IActionResult> UpdateRating(string id, [FromBody] RatingDto ratingDto)
        {
            var transaction = await _context.TrBuyerTransactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            transaction.Rating = ratingDto.Rating;
            transaction.RatingComment = ratingDto.RatingComment;
            transaction.DateUp = DateTime.Now;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("detail/{detailId}/rating")]
        public async Task<IActionResult> UpdateProductRating(string detailId, [FromBody] RatingDto ratingDto)
        {
            var detail = await _context.TrBuyerTransactionDetails.FindAsync(detailId);

            if (detail == null || detail.IsActive != true)
            {
                return NotFound("Transaction detail not found");
            }

            if (ratingDto.Rating < 1 || ratingDto.Rating > 5)
            {
                return BadRequest("Rating must be between 1 and 5");
            }

            if (!string.IsNullOrEmpty(ratingDto.RatingComment))
            {
                if (ratingDto.RatingComment.Length < 5)
                {
                    return BadRequest("Komentar minimal 5 karakter");
                }
                if (ratingDto.RatingComment.Length > 1000)
                {
                    return BadRequest("Komentar maksimal 1000 karakter");
                }
            }

            detail.Rating = ratingDto.Rating;
            detail.RatingComment = ratingDto.RatingComment;
            detail.DateUp = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Rating berhasil disimpan" });
        }

        [HttpDelete("detail/{detailId}/rating")]
        public async Task<IActionResult> DeleteProductRating(string detailId)
        {
            var detail = await _context.TrBuyerTransactionDetails.FindAsync(detailId);

            if (detail == null || detail.IsActive != true)
            {
                return NotFound("Transaction detail not found");
            }

            detail.Rating = null;
            detail.RatingComment = null;
            detail.DateUp = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Ulasan berhasil dihapus" });
        }

        [HttpGet("user/{userId}/history")]
        public async Task<ActionResult<IEnumerable<object>>> GetUserHistory(
            string userId,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            var query = _context.TrBuyerTransactions
                .Where(t => t.IdUser == userId && t.IsActive == true);

            if (from.HasValue && to.HasValue)
            {
                var toDate = to.Value.Date.AddDays(1).AddSeconds(-1);
                query = query.Where(t => t.DateIn >= from.Value.Date && t.DateIn <= toDate);
            }

            var transactions = await query
                .OrderByDescending(t => t.DateIn)
                .Select(t => new
                {
                    t.IdBuyerTransaction,
                    t.IdUser,
                    t.IdPayment,
                    t.FinalPrice,
                    t.DateIn,
                    t.IsActive,
                    Payment = new
                    {
                        t.Payment.IdPayment,
                        t.Payment.PaymentName
                    },
                    TransactionDetails = t.TransactionDetails
                        .Where(td => td.IsActive == true)
                        .Select(td => new
                        {
                            td.IdBuyerTransactionDetail,
                            td.IdBuyerTransaction,
                            td.IdProduct,
                            td.Qty,
                            td.PriceOfProduct,
                            td.DiscountProduct,
                            PriceAfterDiscount = (td.PriceOfProduct ?? 0) - (td.DiscountProduct ?? 0),
                            Subtotal = ((td.PriceOfProduct ?? 0) - (td.DiscountProduct ?? 0)) * (td.Qty ?? 0),
                            td.Rating,
                            td.RatingComment,
                            HasRating = td.Rating != null,
                            HasComment = !string.IsNullOrEmpty(td.RatingComment),
                            Product = new
                            {
                                td.Product.IdProduct,
                                td.Product.ProductName,
                                td.Product.ProductDesc,
                                FirstImage = _context.TrProductImages
                                    .Where(img => img.IdProduct == td.IdProduct && img.IsActive == true)
                                    .OrderBy(img => img.IdProductImages)
                                    .Select(img => img.ProductImage)
                                    .FirstOrDefault()
                            }
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(transactions);
        }
        public class RatingDto
        {
            public int Rating { get; set; }
            public string RatingComment { get; set; }
        }

        public class CreateTransactionDto
        {
            public string IdUser { get; set; }
            public string IdPayment { get; set; }
            public decimal? FinalPrice { get; set; }
            public List<CreateTransactionDetailDto> TransactionDetails { get; set; } = new();
        }

        public class CreateTransactionDetailDto
        {
            public string IdProduct { get; set; }
            public int? Qty { get; set; }
            public decimal? PriceOfProduct { get; set; }
            public decimal? DiscountProduct { get; set; }
        }

    }
}