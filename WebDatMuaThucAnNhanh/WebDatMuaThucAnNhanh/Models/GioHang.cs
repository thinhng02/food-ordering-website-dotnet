using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDatMuaThucAnNhanh.Models
{
    public class GioHang
    {
        [Key]
        public int Id { get; set; }
        public int ThucAnId { get; set; }
        [ForeignKey("ThucAnId")]
        [ValidateNever]
        public ThucAn ThucAn { get; set; }
        public int Quantity { get; set; }
        public string ApplicationUserId { get; set; }
        [ForeignKey("ApplicationUserId")]
        [ValidateNever]
        public ApplicationUser ApplicationUser { get; set; }
        [NotMapped]
        public double FoodPrice { get; set; }

    }
}
