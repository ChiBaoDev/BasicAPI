using System.ComponentModel.DataAnnotations;

namespace BasicAPI.Dtos
{
    public class ProductUpdateDto
    {
        [Required(ErrorMessage = "Tên sản phẩm không được để trống.")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue,
            ErrorMessage = "Giá phải lớn hơn 0.")]
        public decimal Price { get; set; }
    }
}