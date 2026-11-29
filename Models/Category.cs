using System.ComponentModel.DataAnnotations;

namespace _31241022898_NguyenHoangBaoNghi.Models;

public class Category
{
    [Key]
    public int Id { get; set; }

    [Display(Name = "Tên thể loại")]
    [Required(ErrorMessage = "Vui lòng nhập tên thể loại")]
    [StringLength(200)]
    public string Name { get; set; }

    public virtual IList<Product> Products { get; set; }
}