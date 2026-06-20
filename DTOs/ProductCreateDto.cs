using System.ComponentModel.DataAnnotations;

namespace ClickSambo.API.DTOs
{
    public class ProductCreateDto
    {
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        public string Name { get; set; } = string.Empty;

        [Range(0.1, 100000, ErrorMessage = "Geçerli bir fiyat giriniz.")]
        public decimal Price { get; set; }

        public int Stock { get; set; }
    }
}