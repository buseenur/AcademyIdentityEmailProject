using AcademyIdentityEmailProject.Context;
using AcademyIdentityEmailProject.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;

namespace AcademyIdentityEmailProject.Controllers
{

	[Authorize]
	public class MessageController : Controller
	{
		private readonly EmailContext _emailContext;
		private readonly UserManager<AppUser> _userManager; /*giriş yapan kullanıcının bilgisinini yakalıyoruz*/

		public MessageController(EmailContext emailContext, UserManager<AppUser> userManager)
		{
			_emailContext = emailContext;
			_userManager = userManager;
		}

		public async Task<IActionResult> Inbox()
		{
			var user = await _userManager.GetUserAsync(User);

			var message = _emailContext.Messages
				.Where(x => x.ReceiverEmail == user.Email)
				.OrderByDescending(x => x.SendDate)
				.ToList();

			return View(message);
		}

		public async Task<IActionResult> Sendbox()
		{
			var sender = await _userManager.GetUserAsync(User); /*sisteme giriş yapan,login olan kullanıcıyı temsil ediyo*/

			var messageList = _emailContext.Messages
				.Where(x => x.SenderEmail == sender.Email)
				.ToList();

			return View(messageList);
		}

		[HttpGet]
		public IActionResult CreateMessage()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> CreateMessage(Message message)
		{
			var values = await _userManager.GetUserAsync(User);

			message.SendDate = DateTime.Now;
			message.SenderEmail = values.Email;
			message.IsRead = false;
			message.CategoryId = 1;
			_emailContext.Messages.Add(message);
			_emailContext.SaveChanges();
			return RedirectToAction("Sendbox");
		}

	


	}
}
