using Microsoft.AspNetCore.Mvc;

namespace AcademyIdentityEmailProject.Controllers
{
	public class MessageLayoutController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
