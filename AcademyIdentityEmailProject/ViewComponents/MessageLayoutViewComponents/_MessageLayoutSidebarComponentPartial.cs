using Microsoft.AspNetCore.Mvc;

namespace AcademyIdentityEmailProject.ViewComponents.MessageLayoutViewComponents
{
	public class _MessageLayoutSidebarComponentPartial : ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
