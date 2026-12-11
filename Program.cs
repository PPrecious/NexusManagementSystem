
using Azure.Core;
using Azure.Messaging.ServiceBus;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexusManagementSystem.Data;
using NexusManagementSystem.Models;
using NexusManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString =
    builder.Configuration.GetConnectionString("NexusDatabase");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "The NexusDatabase connection string is missing.");
}

builder.Services.AddDbContext<NexusDbContext>(options =>
    options.UseSqlServer(connectionString)
);

builder.Services.AddIdentity<NexusUser, IdentityRole>(options =>
{
    // Password requirements
    options.Password.RequiredLength = 12;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;

    // Account lockout
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(15);

    // User requirements
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<NexusDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";

    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PhotoAccess", policy =>
        policy.RequireRole("FloorManager"));
});

builder.Services.AddScoped<IPhotoStorage, AzurePhotoStorage>();

builder.Services.AddScoped<IMessagePublisher,
    ServiceBusMessagePublisher>();

var storageName =
    builder.Configuration["Azure:Storage:AccountName"];

var serviceBusNamespace =
    builder.Configuration[
        "Azure:ServiceBus:FullyQualifiedNamespace"];

TokenCredential? azureCredential = null;

if (!string.IsNullOrWhiteSpace(storageName) ||
    !string.IsNullOrWhiteSpace(serviceBusNamespace))
{
    azureCredential =
        new Azure.Identity.DefaultAzureCredential();
}

if (!string.IsNullOrWhiteSpace(storageName))
{
    var blobUri = new Uri(
        $"https://{storageName}.blob.core.windows.net"
    );

    var blobClient = new BlobServiceClient(
        blobUri,
        azureCredential!
    );

    builder.Services.AddSingleton(blobClient);
}

if (!string.IsNullOrWhiteSpace(serviceBusNamespace))
{
    var serviceBusClient = new ServiceBusClient(
        serviceBusNamespace,
        azureCredential!
    );

    builder.Services.AddSingleton(serviceBusClient);
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

await IdentitySeed.InitializeAsync(
    app.Services,
    app.Configuration
);

app.Run();
