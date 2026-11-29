using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto
{
   public class ProductQueryParameter
    {
        private const int DefalutSizePage = 5;
        private const int MaxSizePage = 10;
        private int _pagesize=DefalutSizePage;
        public int? brandid { get; set; }
        public int? typeid { get; set; }
        public ProductSorting sorting { get; set; }
        public string? Search {  get; set; }
        public int PageSize {
            get
            {
                return _pagesize;
            }
            set 
            {
                _pagesize = value > 0 && value < MaxSizePage ? value : DefalutSizePage;
            } }
        public int PageIndex { get; set; } = 1;


    }
}
