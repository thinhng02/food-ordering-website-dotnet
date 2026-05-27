using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDatMuaThucAnNhanh.Models
{
    public class ChiTietHoaDon
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int HoaDonId { get; set; }
        [ForeignKey("HoaDonId")]
        [ValidateNever]
        public HoaDon HoaDon { get; set; }
        [Required]
        public int ThucAnId { get; set; }
        [ForeignKey("ThucAnId")]
        [ValidateNever]
        public ThucAn ThucAn { get; set; }
        public int Quantity { get; set; }
        public double FoodPrice { get; set; }
    }
}
