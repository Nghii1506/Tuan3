using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _31241022898_NguyenHoangBaoNghi.Models;

public class Product
{
    public int Id { get; set; }

    [Display(Name = "Tên sản phẩm")]
    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Display(Name = "Giá")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Display(Name = "Mô tả")]
    public string Description { get; set; }

    public string ImageUrl { get; set; }

    [NotMapped]
    [Display(Name = "Hình ảnh")]
    public IFormFile ImageUpload { get; set; }

    // Khóa ngoại liên kết với bảng Category
    [Display(Name = "Thể loại")]
    [ForeignKey("CategoryObj")]
    public int? CategoryId { get; set; }

    [Display(Name = "Thể loại")]
    public virtual Category CategoryObj { get; set; }
}