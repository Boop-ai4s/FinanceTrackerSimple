using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTrackerSimple.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public string Comment { get; set; }

        public Category Category { get; set; }

        public string TypeDisplay
        {
            get
            {
                return Category?.Type;
            }
        }

        public string AmountDisplay
        {
            get
            {
                if (Category?.Type == "Расход")
                    return $"-{Amount:C}";
                else
                    return $"+{Amount:C}";
            }
        }
    }
}
