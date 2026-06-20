using System.ComponentModel.DataAnnotations;

namespace ClickSambo.API.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Ürün adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;

        [Range(0.1, 100000, ErrorMessage = "Fiyat 0.1 ile 100.000 arasında olmalıdır.")]
        public decimal Price { get; set; }

        public int Stock { get; set; }
    }
}