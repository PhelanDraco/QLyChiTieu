using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLyChiTieu.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public DateTime OccurredAt { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }

        public int UserId { get; set; }
        public virtual User User { get; set; }

        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
    }
}
