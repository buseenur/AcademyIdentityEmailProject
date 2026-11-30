using AcademyIdentityEmailProject.Context;
using Microsoft.AspNetCore.Mvc;

namespace AcademyIdentityEmailProject.Controllers
{
	public class MessageController : Controller
	{
		private readonly EmailContext _emailContext;

		public MessageController(EmailContext emailContext)
		{
			_emailContext = emailContext;
		}

		public IActionResult Inbox()
		{
			var value = _emailContext.Messages.ToList();
			return View(value);
		}
		public IActionResult Sendbox()
		{
			return View();
		}
		public IActionResult CreateMessage()
		{
			return View();
		}
	}
}
