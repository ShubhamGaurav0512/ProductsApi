using System.ComponentModel.DataAnnotations;

namespace ProductsApi.DTOs
{
    /// <summary>
    /// Payload used to update an existing product. All fields are required
    /// since this implements a full (PUT) replace semantics.
    /// </summary>
    public class UpdateProductDto
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(50)]
        public string Sku { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
