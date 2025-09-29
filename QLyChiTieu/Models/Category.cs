using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLyChiTieu.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public bool IsIncome { get; set; } // true = Thu nhập, false = Chi tiêu

        public virtual ICollection<Transaction> Transactions { get; set; }
    }
}