using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SplitwiseBlazor.Data;
using SplitwiseBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<IdentityUser>()
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

builder.Services.AddScoped<ExpenseService>();
builder.Services.AddScoped<BalanceService>();
builder.Services.AddScoped<SettlementService>();
builder.Services.AddScoped<GroupService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

DbSeeder.Seed(app);

app.Run();
