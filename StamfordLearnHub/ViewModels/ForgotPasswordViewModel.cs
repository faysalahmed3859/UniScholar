using System.ComponentModel.DataAnnotations;

namespace StamfordLearnHub.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
