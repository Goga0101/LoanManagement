using Loan.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loan.Shared.DTOs
{
    public class LoanApplicationDTO : LoanApplicationCreateDTO
    {
        public int Id { get; set; }
        public LoanStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public ClientDTO? Client { get; set; }
        public IEnumerable<RepaymentScheduleDTO>? Repayments { get; set; } = new List<RepaymentScheduleDTO>();
    }
}
