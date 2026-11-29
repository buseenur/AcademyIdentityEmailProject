using AcademyIdentityEmailProject.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AcademyIdentityEmailProject.Context
{
	public class EmailContext : IdentityDbContext<AppUser>
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Server=BUSENUR-PC\\SQLEXPRESS01;initial catalog=AcademyIdentityEmail;integrated security=true;trust server certificate=true");
		}
		public DbSet<Category> Categories{ get; set; }
		public DbSet<Message> Messages{ get; set; }
		
	}
}
