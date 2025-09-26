using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Homework_6.Models
{
    public class Product
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public double Price { get; set; }

        public double ActionPrice { get; set; }
        public string Description { get; set; } = string.Empty;

        public string DescripyionField1 { get; set; } = string.Empty;

        public string DescripyionField2 { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public Guid? CategoryId { get; set; } 

        public virtual Category Category { get; set; } = new Category();

        public virtual List<Cart> Carts { get; set; } = new List<Cart>();

        public virtual List<KeyParams> KeyWords { get; set; } = new List<KeyParams>();
    }
}
