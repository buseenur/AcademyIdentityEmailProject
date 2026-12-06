using Microsoft.AspNetCore.Mvc;
using AcademyIdentityEmailProject.Entities;
using Microsoft.AspNetCore.Identity;
using AcademyIdentityEmailProject.Context;
using Microsoft.EntityFrameworkCore;

namespace AcademyIdentityEmailProject.ViewComponents.MessageLayoutViewComponents
{
	public class _MessageLayoutSidebarComponentPartial : ViewComponent
	{
		private readonly EmailContext _emailContext;
		private readonly UserManager<AppUser> _userManager;

		public _MessageLayoutSidebarComponentPartial(UserManager<AppUser> userManager, EmailContext emailContext)
		{
			_userManager = userManager;
			_emailContext = emailContext;
		}

		//public async Task<IViewComponentResult>  InvokeAsync()
		//{
		//	var user = await _userManager.GetUserAsync(HttpContext.User);

		//	var unreadCount = await _emailContext.Messages.CountAsync(x => x.ReceiverEmail == user.Email && !x.IsRead);
		//	ViewBag.UnreadCount = unreadCount;

		//	var draftCount = await _emailContext.Messages.CountAsync(x => x.SenderEmail == user.Email && x.IsDraft);
		//	ViewBag.DraftCount = draftCount;

		//	var starredCount = await _emailContext.Messages.CountAsync(x => (x.SenderEmail == user.Email || x.ReceiverEmail == user.Email) && x.IsStarred);
		//	ViewBag.StarredCount = starredCount;



		//	return View(unreadCount);
		//}

		public async Task<IViewComponentResult> InvokeAsync()
		{
			var user = await _userManager.GetUserAsync(HttpContext.User);

			if (user == null)
			{
				return View(0);
			}

			var unreadCount = await _emailContext.Messages.CountAsync(x => x.ReceiverEmail == user.Email && !x.IsRead);
			ViewBag.UnreadCount = unreadCount;

			var draftCount = await _emailContext.Messages.CountAsync(x => x.SenderEmail == user.Email && x.IsDraft);
			ViewBag.DraftCount = draftCount;

			var starredCount = await _emailContext.Messages.CountAsync(x => (x.SenderEmail == user.Email || x.ReceiverEmail == user.Email) && x.IsStarred);
			ViewBag.StarredCount = starredCount;

			return View(unreadCount);
		}
	}
}
