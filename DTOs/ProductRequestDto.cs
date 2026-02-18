using System.ComponentModel.DataAnnotations;

namespace ProductCatalogApi.Dtos
{
    public class ProductRequestDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Price { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Category { get; set; }
    }
}