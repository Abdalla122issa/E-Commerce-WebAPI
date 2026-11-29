using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Module
{
    public class Product:BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; }
        public string PictureUrl {  get; set; }
        public decimal Price {  get; set; }
        public ProductName productName { get; set; } //nav prop [one]
        public int BrandId {  get; set; } //fk
        public ProductType productType { get; set; }//nav prop[one]
        public int TypeId {  get; set; }//fk
    }
}
