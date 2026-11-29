using AcademyIdentityEmailProject.Entities;
using AcademyIdentityEmailProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AcademyIdentityEmailProject.Controllers
{
	public class RegisterController : Controller
	{
		private readonly UserManager<AppUser> _userManager;

		public RegisterController(UserManager<AppUser> userManager)
		{
			_userManager = userManager;
		}
		[HttpGet]
		public IActionResult SignUp()
		{
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> SignUp(UserRegisterViewModel userRegisterViewModel)
		{
			AppUser appUser = new AppUser()
			{
				Name = userRegisterViewModel.Name,
				SurName = userRegisterViewModel.SurName,
				Email = userRegisterViewModel.Email,
				UserName = userRegisterViewModel.Username
			};
			var result = await _userManager.CreateAsync(appUser,userRegisterViewModel.Password);
			if (result.Succeeded)
			{
				return RedirectToAction("SignIn", "Login");
			}
			return View();
			 
		}
	}
}
