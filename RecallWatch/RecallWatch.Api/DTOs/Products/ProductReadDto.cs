namespace RecallWatch.Api.DTOs.Products
{
    // Represents product information returned to API consumers.
    public class ProductReadDto
    {
        public int ProductId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;
    }
}