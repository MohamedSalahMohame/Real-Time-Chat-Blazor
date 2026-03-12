using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Real_Time_Chat;
using Real_Time_Chat.Data;
using Real_Time_Chat.Hubs;
using Real_Time_Chat.Shared;
using System.ComponentModel;
using System.Runtime.CompilerServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();



builder.Services.AddSignalR();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();



app.MapHub<ChatHub>("/chathub");



app.MapBlazorHub();
app.MapFallbackToPage("/_Host");//Any url will go to _Host   Then Blazor Router decides which page to open.

app.Run();





//In this project there are two layout layers. The first is the ASP.NET layout Razor Layout (_Layout.cshtml),
//which is responsible for loading CSS files, JavaScript files, and the basic HTML structure of the page. 
//The second is the Blazor layout (MainLayout.razor), which controls the user interface of the application, 
//including elements like the Navbar, Sidebar, and the page body where Blazor pages are displayed.



//Browser
//   ↓
//Program.cs
//   ↓
//_Host.cshtml
//   ↓
//_Layout.cshtml  ← تحميل CSS هنا
//   ↓
//App.razor
//   ↓
//Router
//   ↓
//MainLayout.razor
//   ↓
//Page (Chat / Index)