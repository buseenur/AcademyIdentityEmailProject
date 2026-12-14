using AcademyIdentityEmailProject.Context; // Kendi Context namespace'ini kontrol et
using AcademyIdentityEmailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademyIdentityEmailProject.ViewComponents.MessageLayoutViewComponents
{
	public class _MessageLayoutNavbarComponentPartial : ViewComponent
	{
		private readonly UserManager<AppUser> _userManager;
		private readonly EmailContext _emailContext;

		public _MessageLayoutNavbarComponentPartial(UserManager<AppUser> userManager, EmailContext emailContext)
		{
			_userManager = userManager;
			_emailContext = emailContext;
		}

		public async Task<IViewComponentResult> InvokeAsync()
		{
			var user = await _userManager.GetUserAsync(HttpContext.User);

			var query = HttpContext.Request.Query["query"].ToString();
			ViewBag.SearchQuery = query;

			var foundMessages = new List<Message>();

			if (user != null && !string.IsNullOrWhiteSpace(query))
			{
				var term = query.Trim().ToLower();

				foundMessages = await _emailContext.Messages
					.Where(m =>
						(m.ReceiverEmail == user.Email || m.SenderEmail == user.Email) &&
						(
							(m.Subject != null && m.Subject.ToLower().Contains(term)) ||
							(m.MessageDetail != null && m.MessageDetail.ToLower().Contains(term)) ||
							(m.SenderEmail != null && m.SenderEmail.ToLower().Contains(term)) ||
							(m.ReceiverEmail != null && m.ReceiverEmail.ToLower().Contains(term))
						))
					.OrderByDescending(m => m.SendDate)
					.Take(10)
					.ToListAsync();
			}

			ViewBag.FoundMessages = foundMessages;
			return View(user);
		}
	}
}