using AcademyIdentityEmailProject.Context;
using AcademyIdentityEmailProject.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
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

		[HttpGet]
		public async Task<IActionResult> InboxCount()
		{
			var user = await _userManager.GetUserAsync(User);

			ViewBag.InboxCount = await _emailContext.Messages
				.CountAsync(x => x.ReceiverEmail == user.Email && !x.IsRead);

			return View();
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
		public async Task<IActionResult> DraftCount()
		{
			var user = await _userManager.GetUserAsync(User);

			ViewBag.Draft = await _emailContext.Messages
				.CountAsync(x => x.SenderEmail == user.Email && x.IsDraft);

			return View();
		}

		public async Task<IActionResult> Drafts()
		{
			var user = await _userManager.GetUserAsync(User);

			var draftMessages = await _emailContext.Messages
				.Where(x => x.SenderEmail == user.Email && x.IsDraft)
				.OrderByDescending(x => x.SendDate)
				.ToListAsync();

			return View(draftMessages);
		}

		[HttpGet]
		public async Task<IActionResult> CreateMessage()
		{
			await LoadCategoriesAsync();
			return View();
		}


		[HttpPost]
		public async Task<IActionResult> CreateMessage(Message message, bool isDraft = false)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user == null)
				return Challenge();

			if (!isDraft && !ModelState.IsValid)
				return View(message);

			message.SendDate = DateTime.Now;
			message.SenderEmail = user.Email;
			message.ReceiverEmail = string.IsNullOrWhiteSpace(message.ReceiverEmail)
				? (isDraft ? "(Alıcı Belirtilmedi)" : string.Empty)
				: message.ReceiverEmail.Trim();
			message.Subject = string.IsNullOrWhiteSpace(message.Subject)
				? (isDraft ? "(Konusuz Taslak)" : string.Empty)
				: message.Subject.Trim();
			message.MessageDetail = message.MessageDetail ?? string.Empty;
			message.IsRead = false;
			message.IsDraft = isDraft;
			message.CategoryId = message.CategoryId == 0 ? 1 : message.CategoryId;

			_emailContext.Messages.Add(message);
			await _emailContext.SaveChangesAsync();

			if (isDraft)
			{
				TempData["SuccessMessage"] = "Mesaj taslaklara kaydedildi.";
				return RedirectToAction("Drafts");
			}

			return RedirectToAction("Sendbox");
		}

		private async Task LoadCategoriesAsync(int? selectedId = null)
		{
			var categories = await _emailContext.Categories
				.OrderBy(x => x.CategoryName) // veya .OrderBy(x => x.CategoryId)
				.ToListAsync();

			ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName", selectedId);
			ViewBag.CategoryList = categories; // İstersen Razor'da doğrudan @foreach ile de gezebilirsin
		}

		//[HttpPost]
		//public async Task<IActionResult> CreateMessage(Message message)
		//{
		//	var values = await _userManager.GetUserAsync(User);

		//	message.SendDate = DateTime.Now;
		//	message.SenderEmail = values.Email;
		//	message.IsRead = false;
		//	message.CategoryId = 1;
		//	_emailContext.Messages.Add(message);
		//	_emailContext.SaveChanges();
		//	return RedirectToAction("Sendbox");
		//}

		[HttpGet]
		public async Task<IActionResult> MessageDetail(int id)
		{
			// 1. Giriş yapan kullanıcıyı bul
			var user = await _userManager.GetUserAsync(User);

			if (user == null)
			{
				return Challenge();
			}

			// 2. Mesajı ve kategorisini veritabanından getir
			var message = await _emailContext.Messages
				.Include(x => x.Category)
				.FirstOrDefaultAsync(x => x.MessageId == id);

			if (message == null)
			{
				return NotFound();
			}

			// 3. Kullanıcının mesajın göndericisi veya alıcısı olduğunu kontrol et
			bool isReceiver = message.ReceiverEmail == user.Email;
			bool isSender = message.SenderEmail == user.Email;
			ViewBag.IsSender = isSender;

			if (!isReceiver && !isSender)
			{
				return Forbid();
			}

			// 4. Mesajı alıcı açtıysa okunmuş olarak işaretle
			if (isReceiver && !message.IsRead)
			{
				message.IsRead = true;
				await _emailContext.SaveChangesAsync();
			}

			// 5. Mesajı detay sayfasına gönder
			return View(message);
		}

		public IActionResult DeleteMessage(int id)
		{
			var value = _emailContext.Messages.Find(id);
			_emailContext.Messages.Remove(value);
			_emailContext.SaveChanges();
			return RedirectToAction("Inbox");
		}

		[HttpGet]
		public async Task<IActionResult> MarkAsUnread(int id)
		{
			var user = await _userManager.GetUserAsync(User);
			var message = await _emailContext.Messages.FindAsync(id);

			if (user == null || message == null)
				return NotFound();

			if (message.ReceiverEmail != user.Email)
				return Forbid();

			message.IsRead = false;

			await _emailContext.SaveChangesAsync();

			return RedirectToAction("MessageDetail", new { id });
		}

		[HttpGet]
		public async Task<IActionResult> ToggleStar(int id)
		{
			var user = await _userManager.GetUserAsync(User);
			var message = await _emailContext.Messages.FindAsync(id);

			if (user == null || message == null)
				return NotFound();

			if (message.ReceiverEmail != user.Email &&
				message.SenderEmail != user.Email)
				return Forbid();

			message.IsStarred = !message.IsStarred;

			await _emailContext.SaveChangesAsync();

			return RedirectToAction("MessageDetail", new { id });
		}

		[HttpGet]
		public async Task<IActionResult> Starred()
		{
			var user = await _userManager.GetUserAsync(User);

			if (user == null)
				return Challenge();

			var starredMessages = await _emailContext.Messages
				.Where(x => (x.SenderEmail == user.Email ||
							 x.ReceiverEmail == user.Email)
							 && x.IsStarred)
				.OrderByDescending(x => x.SendDate)
				.ToListAsync();

			return View(starredMessages);
		}

		[HttpGet]
		public async Task<IActionResult> SaveToDraft(int id)
		{
			var user = await _userManager.GetUserAsync(User);
			var message = await _emailContext.Messages.FindAsync(id);

			if (user == null || message == null)
				return NotFound();

			if (message.SenderEmail != user.Email)
				return Forbid();

			message.IsDraft = true;

			await _emailContext.SaveChangesAsync();

			return RedirectToAction("Drafts", "Message");
		}




	}
}
