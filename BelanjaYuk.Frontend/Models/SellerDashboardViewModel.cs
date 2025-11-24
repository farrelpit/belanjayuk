namespace BelanjaYuk.Frontend.Models
{
    public class SellerDashboardViewModel
    {
        public UserInfo CurrentUser { get; set; }
        public SellerStatusDto SellerStatus { get; set; }
    }

    public class ManageProductsViewModel
    {
        public UserInfo CurrentUser { get; set; }
        public SellerStatusDto SellerStatus { get; set; }
        public List<SellerProductDto> Products { get; set; } = new List<SellerProductDto>();
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
        public string SearchQuery { get; set; }
    }

    public class SellerProductDto
    {
        public string IdProduct { get; set; }
        public string ProductName { get; set; }
        public string ProductDesc { get; set; }
        public decimal? Price { get; set; }
        public decimal? Discount { get; set; }
        public string IdCategory { get; set; }
        public string CategoryName { get; set; }
        public string FirstImage { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateIn { get; set; }

        public decimal FinalPrice => Price.HasValue && Discount.HasValue
            ? Price.Value - Discount.Value
            : Price ?? 0;
    }
}