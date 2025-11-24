BelanjaYuk\Models\LtGender.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.Models
{
    public class LtGender
    {
        [Key]
        [MaxLength(36)]
        public string IdGender { get; set; }

        [MaxLength(50)]
        public string GenderName { get; set; }

        public DateTime? DateIn { get; set; }
        public DateTime? DateUp { get; set; }

        [MaxLength(36)]
        public string UserIn { get; set; }

        [MaxLength(36)]
        public string UserUp { get; set; }

        public bool IsActive { get; set; }
    }
}