using AcademyIdentityEmailProject.Entities;
using AcademyIdentityEmailProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AcademyIdentityEmailProject.Controllers
{
	public class LoginController : Controller
	{
		private readonly SignInManager<AppUser> _signInManager;
		public LoginController(SignInManager<AppUser> signInManager)
		{
			_signInManager = signInManager;
		}

		public IActionResult SignIn()
		{
			return View();
		}


		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> SignIn(UserLoginViewModel userLoginViewModel)
		{
			if (!ModelState.IsValid)
			{
				return View(userLoginViewModel);
			}

			var result = await _signInManager.PasswordSignInAsync(
				userLoginViewModel.UserName,
				userLoginViewModel.Password,
				userLoginViewModel.RememberMe,
				true
			);

			if (result.Succeeded)
			{
				return RedirectToAction("Inbox", "Message");
			}

			if (result.IsLockedOut)
			{
				ModelState.AddModelError(string.Empty,
					"Çok fazla başarısız giriş denemesi yaptınız. Hesabınız 5 dakika kilitlendi.");
			}
			else if (result.IsNotAllowed)
			{
				var user = await _signInManager.UserManager
					.FindByNameAsync(userLoginViewModel.UserName);

				if (user != null && !user.EmailConfirmed)
				{
					ViewBag.UnverifiedEmail = user.Email;

					ModelState.AddModelError(string.Empty,
						"E-posta adresiniz henüz doğrulanmadı. Giriş yapmadan önce doğrulamanız gerekiyor.");
				}
				else
				{
					ModelState.AddModelError(string.Empty,
						"Hesabınız şu anda giriş yapmaya uygun değil.");
				}
			}
			else
			{
				ModelState.AddModelError(string.Empty,
					"Kullanıcı adı veya şifre hatalı.");
			}

			return View(userLoginViewModel);
		}


		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Logout()
		{
			await _signInManager.SignOutAsync();

			return RedirectToAction("SignIn", "Login");
		}

	}
}
