using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loan.Shared.DTOs
{
    public class RepaymentScheduleDTO
    {
        public int Id { get; set; }
        public int LoanId { get; set; }
        public DateTime DueDate { get; set; }
        public decimal AmountToPay { get; set; }
    }
}
