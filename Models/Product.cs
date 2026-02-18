using System.ComponentModel.DataAnnotations;

namespace ProductCatalogApi.Models
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Price { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Category { get; set; }

        protected Product() {}

        public Product(string name, decimal price, string description, string category)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nome é obrigatório.");
            if (price <= 0)
                throw new ArgumentException("Preço deve ser maior que zero.");
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Descrição é obrigatória.");
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Categoria é obrigatória.");

                Id = Guid.NewGuid();
                Name = name;
                Price = price;
                Description = description;
                Category = category;
        }
    }
}