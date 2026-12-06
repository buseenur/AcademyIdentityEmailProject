using AcademyIdentityEmailProject.Context;
using AcademyIdentityEmailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Principal;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<EmailContext>();



builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
	// E-posta doðrulanmadan giriþ yapýlamaz.
	options.SignIn.RequireConfirmedEmail = true;

	// Baþarýsýz giriþ denemeleri
	options.Lockout.MaxFailedAccessAttempts = 5;

	// Kilitlenme süresi
	options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);

	// Yeni kullanýcýlar için kilitleme özelliði
	options.Lockout.AllowedForNewUsers = true;

})
.AddEntityFrameworkStores<EmailContext>()
.AddDefaultTokenProviders();



//E-posta doðrulama

//builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
//{
//	options.SignIn.RequireConfirmedEmail = true;

//})
//.AddEntityFrameworkStores<EmailContext>()
//.AddDefaultTokenProviders();

//Identity eklemesi

//builder.Services.AddIdentity<AppUser, IdentityRole>() 
//    .AddEntityFrameworkStores<EmailContext>()
//    .AddDefaultTokenProviders();

// Add services to the container.
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/ErrorPages/Page{0}", "?statucCode=0");
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Register}/{action=SignUp}/{id?}")
    .WithStaticAssets();


app.Run();
