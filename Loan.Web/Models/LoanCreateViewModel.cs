using System.ComponentModel.DataAnnotations;

namespace Loan.Web.Models
{
    public class LoanCreateViewModel
    {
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

      
        public IEnumerable<ClientViewModel>? Clients { get; set; }
    }
}

