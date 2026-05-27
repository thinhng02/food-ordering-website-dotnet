using System.ComponentModel.DataAnnotations;

namespace WebDatMuaThucAnNhanh.Models
{
    public class Loai
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Không được để trống tên loại!")]
        [Display(Name= "Loại thức ăn")]
        public string Name { get; set; }

    }
}
