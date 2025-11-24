using System;
using System.Collections.Generic;
using System.Linq;

namespace BelanjaYuk.Frontend.Models
{
    public class HistoryViewModel
    {
        public List<TransactionDto> Transactions { get; set; } = new List<TransactionDto>();
        public DateTime? FilterFrom { get; set; }
        public DateTime? FilterTo { get; set; }
        public UserInfoDto CurrentUser { get; set; } = new UserInfoDto();
        public bool HasTransactions => Transactions != null && Transactions.Any();
    }

    public class TransactionDto
    {
        public string IdBuyerTransaction { get; set; }
        public string IdUser { get; set; }
        public string IdPayment { get; set; }
        public decimal? FinalPrice { get; set; }
        public DateTime? DateIn { get; set; }
        public bool? IsActive { get; set; }

        
        public PaymentDto Payment { get; set; }
        public List<TransactionDetailDto> TransactionDetails { get; set; } = new List<TransactionDetailDto>();

        
        public string TransactionDate => DateIn?.ToString("dd MMM yyyy") ?? "-";
        public string TransactionTime => DateIn?.ToString("HH:mm") ?? "-";
        public int TotalItems => TransactionDetails?.Sum(d => d.Qty ?? 0) ?? 0;
    }

    public class TransactionDetailDto
    {
        public string IdBuyerTransactionDetail { get; set; }
        public string IdBuyerTransaction { get; set; }
        public string IdProduct { get; set; }
        public int? Qty { get; set; }
        public decimal? PriceOfProduct { get; set; }
        public decimal? DiscountProduct { get; set; }
        public int? Rating { get; set; }
        public string RatingComment { get; set; }
        public DateTime? DateIn { get; set; }
        public DateTime? DateUp { get; set; }
        public bool? IsActive { get; set; }

        
        public ProductDto Product { get; set; }

        
        public decimal PriceAfterDiscount => (PriceOfProduct ?? 0) - (DiscountProduct ?? 0);
        public decimal Subtotal => PriceAfterDiscount * (Qty ?? 0);
        public bool HasRating => Rating.HasValue && Rating > 0;
        public bool HasComment => !string.IsNullOrWhiteSpace(RatingComment);
    }

    public class PaymentDto
    {
        public string IdPayment { get; set; }
        public string PaymentName { get; set; }
    }

    public class UserInfoDto
    {
        public string IdUser { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
    }
}