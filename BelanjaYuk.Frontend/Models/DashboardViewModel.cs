using System.Collections.Generic;

namespace BelanjaYuk.Frontend.Models
{
    
    public class DashboardViewModel
    {
        public UserInfo CurrentUser { get; set; }
        public List<ProductDto> Products { get; set; } = new List<ProductDto>();
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
        public string SelectedCategory { get; set; } = "all";
        public string SearchQuery { get; set; }
        public SellerStatusDto? SellerStatus { get; set; }
    }

    
    public class UserInfo
    {
        public string IdUser { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
    }


    public class ProductDto
    {
        public string IdProduct { get; set; }
        public string ProductName { get; set; }
        public string ProductDesc { get; set; }
        public decimal? Price { get; set; }
        public decimal? Discount { get; set; }
        public string IdCategory { get; set; }
        public string CategoryName { get; set; } 

        public string FirstImage { get; set; }

        public decimal Rating { get; set; } = 0m;
        public int ReviewCount { get; set; } = 0;
        public int TotalSold { get; set; } = 0;
        public bool IsActive { get; set; } 

        public decimal FinalPrice { get; set; }

        public CategoryDto Category { get; set; }
        public List<ProductImageDto> ProductImages { get; set; } = new List<ProductImageDto>();
    }

    public class CategoryDto
    {
        public string IdCategory { get; set; }
        public string CategoryName { get; set; }
    }

    
    public class ProductImageDto
    {
        public string IdProductImages { get; set; }
        public string ProductImage { get; set; }
    }

    
    public class AddToCartRequest
    {
        public string IdUser { get; set; }
        public string IdProduct { get; set; }
        public int Qty { get; set; } = 1;
    }
}