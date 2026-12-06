using System.ComponentModel.DataAnnotations;
namespace AcademyIdentityEmailProject.Models
{
	public class UserLoginViewModel
	{
		[Required(ErrorMessage ="Kullanıcı adı boş geçilemez")]
		public string UserName { get; set; } = string.Empty;

		[Required(ErrorMessage = "Şifre boş geçilemez")]
		public string Password { get; set; } = string.Empty;

		public bool RememberMe { get; set; }
	}
}
