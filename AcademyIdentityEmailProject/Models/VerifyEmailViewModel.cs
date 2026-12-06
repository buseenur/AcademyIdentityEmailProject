using System.ComponentModel.DataAnnotations;

namespace AcademyIdentityEmailProject.Models
{
	public class VerifyEmailViewModel
	{
		[Required(ErrorMessage = "Doğrulama kodu zorunludur.")]
		[StringLength(6, MinimumLength = 6, ErrorMessage = "Kod 6 haneli olmalıdır")]
		public string VerificationCode { get; set; } = string.Empty;

		[Required(ErrorMessage ="E-posta adresi zorunludur")]
		public string Email { get; set; } = string.Empty;
	}
}
