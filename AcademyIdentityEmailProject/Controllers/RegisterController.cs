using AcademyIdentityEmailProject.Entities;
using AcademyIdentityEmailProject.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using MimeKit;



namespace AcademyIdentityEmailProject.Controllers
{
	public class RegisterController : Controller
	{
		private readonly UserManager<AppUser> _userManager;
		private readonly IConfiguration _configuration;


			
		public RegisterController(UserManager<AppUser> userManager,IConfiguration configuration)
		{
			_userManager = userManager;
			_configuration = configuration;
		}


		[HttpGet]
		public IActionResult SignUp()
		{
			return View();
		}
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> SignUp(UserRegisterViewModel userRegisterViewModel)
		{
			if (!ModelState.IsValid)
			{
				return View(userRegisterViewModel);
			}

			Random random = new Random();
			int validationCode = random.Next(100000, 1000000);

			DateTime now = DateTime.UtcNow;

			AppUser appUser = new AppUser()
			{
				Name = userRegisterViewModel.Name,
				SurName = userRegisterViewModel.SurName,
				Email = userRegisterViewModel.Email,
				UserName = userRegisterViewModel.Username,
				ValidCode = validationCode,
				ValidCodeExpireDate = DateTime.Now.AddMinutes(3),
				LastVerificationEmailSentAt = now,
			};
			var result = await _userManager.CreateAsync(appUser, userRegisterViewModel.Password);
			if (result.Succeeded)
			{
				MimeMessage mimeMessage = new MimeMessage();

				MailboxAddress mailboxAddressFrom = new MailboxAddress("Identity Postane", "kvrck.buse@gmail.com");
				mimeMessage.From.Add(mailboxAddressFrom);

				MailboxAddress mailboxAddressTo = new MailboxAddress(userRegisterViewModel.Name + " " + userRegisterViewModel.SurName, userRegisterViewModel.Email);
				mimeMessage.To.Add(mailboxAddressTo);

				mimeMessage.Subject = "Doğrulama Kodu";

				var bodyBuilder = new BodyBuilder();
				bodyBuilder.TextBody = "Doğrulama kodunuz: " + validationCode;
				bodyBuilder.HtmlBody = $@"
                        <!DOCTYPE html>
                        <html lang='tr'>
                        <head>
                            <meta charset='UTF-8'>
                            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                            <title>E-posta Doğrulama</title>
                        </head>

                        <body style='margin:0; padding:0; background-color:#F3EBDD;
                                     font-family:Arial, Helvetica, sans-serif;'>

                        <table width='100%' cellpadding='0' cellspacing='0'
                               style='background-color:#F3EBDD; padding:40px 15px;'>
                        <tr>
                        <td align='center'>

                        <table width='100%' cellpadding='0' cellspacing='0'
                               style='max-width:550px; background-color:#FBF8F1;
                                      border-radius:14px; overflow:hidden;'>

                            <!-- Üst başlık -->
                            <tr>
                                <td align='center'
                                    style='background-color:#53634F; padding:32px 20px;'>

                                    <h1 style='margin:0; color:#FBF8F1;
                                               font-size:25px; letter-spacing:1px;'>
                                        IDENTITY POSTANE
                                    </h1>

                                    <p style='margin:10px 0 0; color:#DCE3D5;
                                              font-size:13px;'>
                                        Güvenli Mesajlaşma Platformu
                                    </p>

                                </td>
                            </tr>

                            <!-- Ana içerik -->
                            <tr>
                                <td align='center' style='padding:40px 30px 20px;'>

                                    <div style='width:65px; height:65px;
                                                line-height:65px; border-radius:50%;
                                                background-color:#E8EBDD;
                                                color:#53634F; font-size:30px;'>
                                        &#9993;
                                    </div>

                                    <h2 style='color:#53634F; font-size:23px;
                                               margin:25px 0 15px;'>
                                        E-posta Adresini Doğrula
                                    </h2>

                                    <p style='color:#6F7569; font-size:15px;
                                              line-height:1.7; margin:0;'>
                                        Merhaba,
                                        <br><br>
                                        Hesabını güvenli bir şekilde oluşturabilmemiz
                                        için aşağıdaki doğrulama kodunu kullan.
                                    </p>

                                </td>
                            </tr>

                            <!-- Doğrulama kodu -->
                            <tr>
                                <td align='center' style='padding:20px 30px 30px;'>

                                    <p style='color:#6F7569; font-size:13px;
                                              letter-spacing:1px; margin-bottom:12px;'>
                                        DOĞRULAMA KODUN
                                    </p>

                                    <div style='display:inline-block;
                                                background-color:#F3EBDD;
                                                border:1px dashed #87977A;
                                                border-radius:10px;
                                                padding:18px 35px;'>

                                        <span style='font-size:32px;
                                                     font-weight:bold;
                                                     letter-spacing:10px;
                                                     color:#53634F;'>
                                            {validationCode}
                                        </span>

                                    </div>

                                    <p style='color:#6F7569; font-size:13px;
                                              line-height:1.6; margin-top:25px;'>
                                        Bu kodu doğrulama ekranına girerek
                                        e-posta adresini onaylayabilirsin.
                                    </p>

                                </td>
                            </tr>

                            <!-- Güvenlik uyarısı -->
                            <tr>
                                <td style='padding:0 30px 35px;'>

                                    <table width='100%' cellpadding='0' cellspacing='0'
                                           style='background-color:#F3EBDD;
                                                  border-left:4px solid #87977A;
                                                  border-radius:5px;'>

                                        <tr>
                                            <td style='padding:15px;'>

                                                <p style='margin:0; color:#53634F;
                                                          font-size:12px; line-height:1.7;'>
                                                    <strong>Güvenlik Hatırlatması:</strong>
                                                    Bu kodu kimseyle paylaşma.
                                                    Bu kayıt işlemini sen başlatmadıysan
                                                    bu e-postayı dikkate alma.
                                                </p>

                                            </td>
                                        </tr>
                                    </table>

                                </td>
                            </tr>

                            <!-- Alt bölüm -->
                            <tr>
                                <td align='center'
                                    style='background-color:#53634F; padding:22px;'>

                                    <p style='color:#FBF8F1; font-size:13px;
                                              margin:0; font-weight:bold;'>
                                        Identity Postane
                                    </p>

                                    <p style='color:#DCE3D5; font-size:11px;
                                              margin:8px 0 0;'>
                                        Bu e-posta otomatik olarak gönderilmiştir.
                                        Lütfen yanıtlamayın.
                                    </p>

                                </td>
                            </tr>

                        </table>

                        </td>
                        </tr>
                        </table>

                        </body>
                        </html>";

				mimeMessage.Body = bodyBuilder.ToMessageBody();

				SmtpClient smtpClient = new SmtpClient();

				smtpClient.Connect(
					"smtp.gmail.com",
					587,
					SecureSocketOptions.StartTls
				);

				smtpClient.Authenticate(
					"kvrck.buse@gmail.com",
					"latt rhsg ndbl igrx"
				);

				smtpClient.Send(mimeMessage);
				smtpClient.Disconnect(true);

				return RedirectToAction("VerifyEmail", "Register", new { email = appUser.Email });
				//return RedirectToAction("SignIn", "Login");
			}
			foreach (var error in result.Errors)
			{
				ModelState.AddModelError(string.Empty, error.Description);
			}
			return View(userRegisterViewModel);

		}

		[HttpGet]
		public async Task<IActionResult> VerifyEmail(string email)
		{
			var user = await _userManager.FindByEmailAsync(email);

			if (user == null)
			{
				return RedirectToAction("SignUp");
			}
			if (user.EmailConfirmed)
			{
				return RedirectToAction("SignIn", "Login");
			}
			VerifyEmailViewModel model = new VerifyEmailViewModel()
			{
				Email = email,
			};
			return View(model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			var user = await _userManager.FindByEmailAsync(model.Email);

			if (user == null)
			{
				ModelState.AddModelError("", "Kullanıcı bulunamadı.");
				return View(model);
			}

			if (user.EmailConfirmed)
			{
				return RedirectToAction("SignIn", "Login");
			}

			if (user.ValidCodeExpireDate == null ||
				user.ValidCodeExpireDate < DateTime.UtcNow)
			{
				ModelState.AddModelError("", "Doğrulama kodunun süresi dolmuş.");
				return View(model);
			}

			if (!int.TryParse(model.VerificationCode, out int enteredCode) ||
				enteredCode != user.ValidCode)
			{
				ModelState.AddModelError("", "Doğrulama kodu hatalı.");
				return View(model);
			}

			user.EmailConfirmed = true;
			user.ValidCode = 0;
			user.ValidCodeExpireDate = null;

			var result = await _userManager.UpdateAsync(user);

			if (!result.Succeeded)
			{
				ModelState.AddModelError("", "E-posta doğrulanırken bir hata oluştu.");
				return View(model);
			}

			return RedirectToAction("SignIn", "Login");
		}


		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> ResendVerificationCode(string email)
		{
			// 1. E-posta adresine göre kullanıcıyı bul.
			var user = await _userManager.FindByEmailAsync(email);

			if (user == null)
			{
				TempData["VerificationMessage"] = "Kullanıcı bulunamadı.";
				return RedirectToAction("SignIn", "Login");
			}

			// 2. E-posta zaten doğrulanmışsa tekrar kod gönderme.
			if (user.EmailConfirmed)
			{
				return RedirectToAction("SignIn", "Login");
			}

			DateTime now = DateTime.UtcNow;

			// 3. Son kod gönderiminin üzerinden 60 saniye geçmesini bekle.
			if (user.LastVerificationEmailSentAt.HasValue &&
				now - user.LastVerificationEmailSentAt.Value < TimeSpan.FromSeconds(60))
			{
				TempData["VerificationMessage"] =
					"Yeni kod göndermeden önce 60 saniyenin dolmasını bekleyiniz.";

				return RedirectToAction("VerifyEmail", new { email = user.Email });
			}

			// 4. Yeni ve güvenli 6 haneli kod üret.
			int validationCode = RandomNumberGenerator.GetInt32(100000, 1000000);

			user.ValidCode = validationCode;
			user.ValidCodeExpireDate = now.AddMinutes(3);

			var updateResult = await _userManager.UpdateAsync(user);

			if (!updateResult.Succeeded)
			{
				TempData["VerificationMessage"] =
					"Doğrulama kodu oluşturulurken bir hata oluştu.";

				return RedirectToAction("VerifyEmail", new { email = user.Email });
			}

			// 5. E-posta ayarlarını güvenli yapılandırmadan oku.
			var senderEmail = _configuration["EmailSettings:Address"];
			var appPassword = _configuration["EmailSettings:AppPassword"];

			if (string.IsNullOrWhiteSpace(senderEmail) ||
				string.IsNullOrWhiteSpace(appPassword) ||
				string.IsNullOrWhiteSpace(user.Email))
			{
				TempData["VerificationMessage"] = "E-posta gönderim ayarları eksik.";
				return RedirectToAction("VerifyEmail", new { email = user.Email });
			}

			try
			{
				// 6. E-posta mesajını oluştur.
				MimeMessage mimeMessage = new MimeMessage();

				mimeMessage.From.Add(
					new MailboxAddress("Identity Postane", senderEmail));

				mimeMessage.To.Add(
					new MailboxAddress(user.Name + " " + user.SurName, user.Email));

				mimeMessage.Subject = "Yeni Doğrulama Kodu";

				var bodyBuilder = new BodyBuilder();

				bodyBuilder.TextBody =
					"Yeni doğrulama kodunuz: " + validationCode +
					"\nBu kod 3 dakika boyunca geçerlidir.";

				bodyBuilder.HtmlBody = $@"
            <html>
            <body style='font-family:Arial;'>
                <h2>E-posta Doğrulama</h2>
                <p>Yeni doğrulama kodunuz:</p>
                <h1 style='letter-spacing:8px;'>{validationCode}</h1>
                <p>Bu kod 3 dakika boyunca geçerlidir.</p>
            </body>
            </html>";

				mimeMessage.Body = bodyBuilder.ToMessageBody();

				// 7. Gmail SMTP üzerinden e-postayı gönder.
				using (SmtpClient smtpClient = new SmtpClient())
				{
					smtpClient.Connect(
						"smtp.gmail.com",
						587,
						SecureSocketOptions.StartTls);

					smtpClient.Authenticate(senderEmail, appPassword);

					smtpClient.Send(mimeMessage);

					smtpClient.Disconnect(true);
				}

				// 8. Son başarılı gönderim zamanını kaydet.
				user.LastVerificationEmailSentAt = DateTime.UtcNow;
				await _userManager.UpdateAsync(user);

				TempData["VerificationMessage"] =
					"Yeni doğrulama kodu e-posta adresinize gönderildi.";
			}
			catch (Exception ex)
			{
				TempData["VerificationMessage"] =
					"E-posta gönderim hatası: " + ex.Message;
			}

			return RedirectToAction("VerifyEmail", new { email = user.Email });
		}

	}
}
