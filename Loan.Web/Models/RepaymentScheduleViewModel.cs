using System.ComponentModel.DataAnnotations;

namespace Loan.Web.Models
{
    public class RepaymentScheduleViewModel
    {
        public int Id { get; set; }

        [Display(Name = "სესხის ID")]
        public int LoanId { get; set; }

        [Display(Name = "გადასახდელი თარიღი")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Display(Name = "გადასახდელი თანხა")]
        public decimal AmountToPay { get; set; }
    }
}
