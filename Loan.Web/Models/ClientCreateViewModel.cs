using System.ComponentModel.DataAnnotations;

namespace Loan.Web.Models
{
    public class ClientCreateViewModel
    {
        [Required(ErrorMessage = "შეიყვანეთ სახელი")]
        [Display(Name = "სახელი")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "შეიყვანეთ გვარი")]
        [Display(Name = "გვარი")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "შეიყვანეთ პირმასანი ნომერი")]
        [Display(Name = "პირადი ნომერი")]
        public string PersonalNumber { get; set; }

        [Required(ErrorMessage = "შეიყვანეთ ყოველთვიური შემოსავალი")]
        [Range(0, double.MaxValue, ErrorMessage = "შემოსავალი უნდა იყოს დადებითი")]
        [Display(Name = "თვიური შემოსავალი")]
        public decimal MonthlyIncome { get; set; }
    }
}
