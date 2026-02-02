using Loan.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace Loan.Web.Models
{
    public class LoanApplicationViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "შეარჩიეთ კლიენტი")]
        [Display(Name = "კლიენტი")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "შეიყვანეთ სესხის თანხა")]
        [Range(0, double.MaxValue, ErrorMessage = "თანხა უნდა იყოს დადებითი")]
        [Display(Name = "თანხა")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "შეიყვანეთ ვადა თვეებში")]
        [Range(1, 360, ErrorMessage = "ვადა უნდა იყოს მინიმუმ 1 თვე")]
        [Display(Name = "ვადა (თვეებში)")]
        public int TermInMonths { get; set; }

        [Display(Name = "სტატუსი")]
        public LoanStatus Status { get; set; } = LoanStatus.Pending;

        [Display(Name = "შექმნის თარიღი")]
        public DateTime CreatedAt { get; set; }

       
        public ClientViewModel? Client { get; set; }

      
        public List<RepaymentScheduleViewModel> Repayments { get; set; } = new List<RepaymentScheduleViewModel>();
    }
}
