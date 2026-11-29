using System.ComponentModel.DataAnnotations;

namespace Shared.Dto.BasketMduleDto
{
    public class BasketItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PictureUrl { get; set; }
        [Range(1,double.MaxValue)]
        public decimal Price { get; set; }
        [Range(1,50)]
        public int Quantity { get; set; }
    }
}