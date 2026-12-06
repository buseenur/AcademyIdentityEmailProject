using System.ComponentModel.DataAnnotations;

namespace AcademyIdentityEmailProject.Models
{
	public class UserRegisterViewModel
	{
		[Required(ErrorMessage ="Ad zorunludur.")]
		public string Name { get; set; }

		[Required(ErrorMessage ="Soyad zorunludur")]
		public string SurName { get; set; }

		[Required(ErrorMessage ="E-posta adresi zorunludur.")]
		[EmailAddress(ErrorMessage ="Geçerli bir e-posta adresi giriniz")]
		public string Email { get; set; }

		[Required(ErrorMessage ="Kullanıcı adı zorunludur.")]
		public string Username { get; set; }

		[Required(ErrorMessage ="Şifre zorunludur")]
		[DataType(DataType.Password)]
		public string Password { get; set; }

		[Required(ErrorMessage ="Şifre tekrarı zorunludur")]
		[DataType(DataType.Password)]
		[Compare(nameof(Password),ErrorMessage = "Şifreler eşleşmiyor")]
		public string ConfirmPassword { get; set; }
	}
}
