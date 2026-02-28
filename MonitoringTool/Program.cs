using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MonitoringTool.Data;
using MonitoringTool.Models;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DevConn")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(opts =>
{   opts.LoginPath = "/Account/Login";      
    opts.AccessDeniedPath = "/Account/AccessDenied";
});


builder.Services.AddControllersWithViews();
builder.Services.AddScoped<DashboardRepository>();
builder.Services.AddScoped<CompletedRepository>();
builder.Services.AddTransient<InstanceTypeRepository>();
builder.Services.AddScoped<InstanceRepository>();
builder.Services.AddTransient<TaskTypeRepository>();
builder.Services.AddScoped<TaskRepository>();


builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ProjectRepository>();
builder.Services.AddScoped<ProjectMemberRepository>();
builder.Services.AddScoped<TaskAlignmentRepository>();
builder.Services.AddScoped<TaskLogsRepository>();

builder.Services.AddHttpContextAccessor();


var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();   
app.UseAuthorization();

await IdentitySeeder.SeedData(app);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}"
);

app.Run();
