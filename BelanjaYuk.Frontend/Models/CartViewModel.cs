using System.Collections.Generic;
using System.Linq;

namespace BelanjaYuk.Frontend.Models
{
    
    public class CartViewModel
    {
        public List<CartItemDto> CartItems { get; set; } = new List<CartItemDto>();
        public List<PaymentMethodDto> PaymentMethods { get; set; } = new List<PaymentMethodDto>();
        public string SelectedPaymentMethod { get; set; }
        public decimal ShippingCost { get; set; } = 0; 
        
        
        public decimal Subtotal => CartItems.Sum(item => item.SubtotalAfterDiscount);
        public decimal TotalDiscount => CartItems.Sum(item => item.DiscountAmount);
        public decimal GrandTotal => Subtotal + ShippingCost;
        public int TotalItems => CartItems.Sum(item => item.Qty ?? 0);
        public bool HasItems => CartItems != null && CartItems.Any();
    }

    
    public class CartItemDto
    {
        public string? IdBuyerCart { get; set; }
        public string? IdUser { get; set; }
        public string? IdProduct { get; set; }
        public int? Qty { get; set; }
        
        
        public ProductInCart Product { get; set; }

        
        public decimal PriceBeforeDiscount => Product?.Price ?? 0;

        
        public decimal DiscountAmount => (Product?.Discount ?? 0) * (Qty ?? 0);

        
        public decimal PriceAfterDiscount => PriceBeforeDiscount - (Product?.Discount ?? 0);

        
        public decimal SubtotalBeforeDiscount => PriceBeforeDiscount * (Qty ?? 0);

        
        public decimal SubtotalAfterDiscount => (PriceBeforeDiscount - (Product?.Discount ?? 0)) * (Qty ?? 0);

    }

    
    public class ProductInCart
    {
        public string IdProduct { get; set; }
        public string ProductName { get; set; }
        public string ProductDesc { get; set; }
        public decimal? Price { get; set; }
        public decimal? Discount { get; set; }
        public List<ProductImageDto> ProductImages { get; set; } = new List<ProductImageDto>();
        
        public string FirstImage => ProductImages != null && ProductImages.Any() 
            ? ProductImages[0].ProductImage 
            : "/images/default-product.png";
    }

    
    public class PaymentMethodDto
    {
        public string IdPayment { get; set; }
        public string PaymentName { get; set; }
    }

    
    public class UpdateCartQuantityRequest
    {
        public string IdBuyerCart { get; set; }
        public int Qty { get; set; }
    }

    
    public class CheckoutRequest
    {
        public string IdUser { get; set; }
        public string IdPayment { get; set; }
        public decimal FinalPrice { get; set; }
        public List<CheckoutItemRequest> Items { get; set; } = new List<CheckoutItemRequest>();
    }

    public class CheckoutItemRequest
    {
        public string IdProduct { get; set; }
        public int Qty { get; set; }
        public decimal PriceOfProduct { get; set; }
        public decimal DiscountProduct { get; set; }
    }

    
    public class CartApiResponseDto
    {
        public string IdBuyerCart { get; set; }
        public string IdUser { get; set; }
        public string IdProduct { get; set; }
        public int Qty { get; set; }
        public ProductInCartApiDto Product { get; set; }
    }

    public class ProductInCartApiDto
    {
        public string IdProduct { get; set; }
        public string ProductName { get; set; }
        public decimal? Price { get; set; }
        public decimal? Discount { get; set; }
    }

}