using System;
using System.Collections.Generic;

namespace BelanjaYuk.Frontend.Models
{
    
    public class SellerRegisterViewModel
    {
        public UserInfoDto CurrentUser { get; set; } = new UserInfoDto();
    }

    
    public class SellerRegisterRequest
    {
        public string IdUser { get; set; } 
        public string StoreName { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string SellerDesc { get; set; } = null!;
        public string Address { get; set; } = null!;
        public bool IsAgree { get; set; }
    }

    
    public class SellerStatusDto
    {
        public string IdUserSeller { get; set; }
        public string IdUser { get; set; }
        public string StoreName { get; set; }
        public string PhoneNumber { get; set; } 
        public string SellerDesc { get; set; }  
        public string Address { get; set; }     
        public string Email { get; set; }       
        public bool IsActive { get; set; }      
        public DateTime? DateIn { get; set; }   
    }



}