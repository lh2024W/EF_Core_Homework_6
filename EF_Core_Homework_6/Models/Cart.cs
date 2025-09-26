using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Homework_6.Models
{
    public class Cart
    {
        public Guid Id { get; set; }

        public Guid? UserId { get; set; }

        public virtual User User { get; set; } = new User();

        public Guid? ProductId { get; set; }

        public virtual Product Product { get; set; } = new Product();

    }
}
