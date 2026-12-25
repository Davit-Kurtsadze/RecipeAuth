using System.ComponentModel.DataAnnotations;
using RecipeAuth.Validation;

namespace RecipeAuth.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "სახელი სავალდებულოა")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "სახელი უნდა იყოს 2-დან 100 სიმბოლომდე")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "ელფოსტა სავალდებულოა")]
        [EmailAddress(ErrorMessage = "ელფოსტის ფორმატი არასწორია")]
        [StringLength(200)]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "პაროლი სავალდებულოა")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "პაროლი უნდა შეიცავდეს მინიმუმ 6 სიმბოლოს")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "პაროლი უნდა შეიცავდეს ასოსა და ციფრს")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [MustBeTrue(ErrorMessage = "გთხოვთ დაეთანხმოთ წესებსა და პირობებს")]
        public bool AgreeToTerms { get; set; }
    }
}
