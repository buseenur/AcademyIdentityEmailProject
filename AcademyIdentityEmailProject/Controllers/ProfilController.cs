using AcademyIdentityEmailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AcademyIdentityEmailProject.Controllers
{
	public class ProfilController : Controller
	{
		private readonly UserManager<AppUser> _userManager;

		public ProfilController(UserManager<AppUser> userManager)
		{
			_userManager = userManager;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			var user = await _userManager.GetUserAsync(User);
			return View(user);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> ForgotPassword(string? email)
		{
			var currentUser = await _userManager.GetUserAsync(User);
			var targetEmail = string.IsNullOrWhiteSpace(email) ? currentUser?.Email : email.Trim();

			if (string.IsNullOrWhiteSpace(targetEmail))
			{
				TempData["ForgotStatus"] = "Geçerli bir e-posta adresi bulunamadı.";
				return RedirectToAction(nameof(Index));
			}

			var user = await _userManager.FindByEmailAsync(targetEmail);
			if (user == null)
			{
				TempData["ForgotStatus"] = "Bu e-posta adresine kayıtlı kullanıcı bulunamadı.";
				return RedirectToAction(nameof(Index));
			}

			var token = await _userManager.GeneratePasswordResetTokenAsync(user);

			// Burada MailKit / MimeKit ile kullanıcının e-postasına sıfırlama bağlantısı veya kodu gönderebilirsin.
			// İstersen ResetPassword sayfasına token ile yönlendirebilir ya da maildeki linkten ResetPassword action'ına gelebilirsin.
			TempData["ResetToken"] = token;
			TempData["ResetEmail"] = user.Email;
			TempData["ForgotStatus"] = "Şifre sıfırlama adımı başlatıldı. Yeni şifrenizi belirleyebilirsiniz.";

			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> ResetPasswordWithToken(string email, string token, string newPassword, string confirmPassword)
		{
			if (newPassword != confirmPassword)
			{
				TempData["ForgotStatus"] = "Yeni şifreler birbirleriyle uyuşmuyor.";
				return RedirectToAction(nameof(Index));
			}

			var user = await _userManager.FindByEmailAsync(email);
			if (user == null)
			{
				TempData["ForgotStatus"] = "Kullanıcı bulunamadı.";
				return RedirectToAction(nameof(Index));
			}

			var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
			if (result.Succeeded)
			{
				TempData["ForgotStatus"] = "Şifreniz başarıyla sıfırlandı.";
				return RedirectToAction(nameof(Index));
			}

			TempData["ForgotStatus"] = string.Join(" ", result.Errors.Select(e => e.Description));
			return RedirectToAction(nameof(Index));
		}
	}
}