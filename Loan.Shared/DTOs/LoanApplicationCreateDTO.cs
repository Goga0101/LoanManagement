using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loan.Shared.DTOs
{
    public class LoanApplicationCreateDTO
    {
        public int ClientId { get; set; }
        public decimal Amount { get; set; }
        public int TermInMonths { get; set; }
    }
}
