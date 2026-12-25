using System.ComponentModel.DataAnnotations;
using RecipeAuth.Validation;

namespace RecipeAuth.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "ელფოსტა სავალდებულოა")]
        [EmailAddress(ErrorMessage = "ელფოსტის ფორმატი არასწორია")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "პაროლი სავალდებულოა")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [MustBeTrue(ErrorMessage = "გთხოვთ დაეთანხმოთ წესებსა და პირობებს")]
        public bool AgreeToTerms { get; set; }
    }
}
