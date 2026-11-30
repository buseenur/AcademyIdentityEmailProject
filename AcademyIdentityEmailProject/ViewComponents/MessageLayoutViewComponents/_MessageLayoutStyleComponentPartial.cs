using Microsoft.AspNetCore.Mvc;

namespace AcademyIdentityEmailProject.ViewComponents.MessageLayoutViewComponents
{
	public class _MessageLayoutStyleComponentPartial : ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
