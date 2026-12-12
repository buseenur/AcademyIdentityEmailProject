using Microsoft.AspNetCore.Mvc;

namespace AcademyIdentityEmailProject.Controllers
{
	public class DashboardController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
