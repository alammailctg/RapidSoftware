using System.ComponentModel.DataAnnotations.Schema;

namespace RapidDapperProject.Features.CQRSServiceImplementation.ModelDto
{
    public class ProductDto
    {
        public int Id { get; set; }
        [Column("ProductName")]
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}
