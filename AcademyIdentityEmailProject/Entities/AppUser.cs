using Microsoft.AspNetCore.Identity;

namespace AcademyIdentityEmailProject.Entities
{
	public class AppUser : IdentityUser
	{
		public string Name { get; set; }
		public string SurName { get; set; }
		public string? ImageUrl { get; set; }
		public string? Description { get; set; }
		public int? ValidCode { get; set; }
		public DateTime? ValidCodeExpireDate { get; set; }
		public DateTime? LastVerificationEmailSentAt { get; set; }
	}
}
