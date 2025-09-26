using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Homework_6.Models
{
    public class KeyParams
    {
        public Guid Id { get; set; }

        public Guid? ProductId { get; set; }

        public virtual Product Product { get; set; } = new Product();

        public Guid? WordId { get; set; }
        public virtual Word Word { get; set; } = new Word();
    }
}
