using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDatMuaThucAnNhanh.Models
{
    public class ThucAn
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public double Price { get; set; }
        public string? ImageUrl { get; set; }
        [Required]
        public int LoaiId { get; set; }
        [ForeignKey("LoaiId")]
        [ValidateNever]
        public Loai Loai { get; set; }
    }
}
