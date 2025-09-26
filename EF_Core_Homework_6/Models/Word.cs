using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Homework_6.Models
{
    public class Word
    {
        public Guid Id { get; set; }
        public string Header { get; set; } = string.Empty;
        public string KeyWord { get; set; } = string.Empty;

        public virtual List<KeyParams> ProductLink { get; set; } = new List<KeyParams>();
    }
}
