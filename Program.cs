using TimeManagementSystem.Services;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews(options =>
{
    options.ModelBinderProviders.Insert(0, new DateTimeModelBinderProvider());
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

// Add session services
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "TimeManagement.Session";
});

// Add distributed memory cache (required for session)
builder.Services.AddDistributedMemoryCache();

// Add HTTP context accessor
builder.Services.AddHttpContextAccessor();

// Add logging with configuration
builder.Services.AddLogging(logging =>
{
    logging.ClearProviders();
    logging.AddConsole();
    logging.AddDebug();
    logging.SetMinimumLevel(LogLevel.Information);
});

// Configure application settings
builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});

// Register your custom services with dependency injection
builder.Services.AddScoped<DatabaseHelper>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<TimeEntryService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.UseSession();

// Test database connection and services on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    
    try
    {
        logger.LogInformation("🔧 Initializing application services...");
        
        // Test Database Connection
        var dbHelper = services.GetRequiredService<DatabaseHelper>();
        bool connectionSuccessful = dbHelper.TestConnection();
        
        if (connectionSuccessful)
        {
            logger.LogInformation("✅ Database connection successful!");
            
            // Test User Service
            var userService = services.GetRequiredService<UserService>();
            var users = userService.GetAllUsers();
            logger.LogInformation($"✅ Found {users.Count} users in database");
            
            // Test Task Service
            var taskService = services.GetRequiredService<TaskService>();
            var taskCount = taskService.GetTotalTaskCount();
            logger.LogInformation($"✅ Found {taskCount} tasks in database");
            
            // Test Time Entry Service
            var timeEntryService = services.GetRequiredService<TimeEntryService>();
            var totalHours = timeEntryService.GetTotalHours();
            logger.LogInformation($"✅ Total hours logged: {totalHours}");
            
            // Log admin credentials for development
            if (app.Environment.IsDevelopment())
            {
                logger.LogInformation("👤 Development Login Credentials:");
                logger.LogInformation("   Admin: username='admin', password='admin123'");
                logger.LogInformation("   User:  username='john', password='admin123'");
            }
        }
        else
        {
            logger.LogError("❌ Database connection failed!");
            logger.LogError("   Please check:");
            logger.LogError("   1. MySQL service is running");
            logger.LogError("   2. Database 'time_management_system' exists");
            logger.LogError("   3. Connection string in appsettings.json is correct");
        }
    }
    catch (Exception ex)
    {
        logger.LogError($"❌ Error during application startup: {ex.Message}");
        logger.LogError($"Stack Trace: {ex.StackTrace}");
        
        if (ex.InnerException != null)
        {
            logger.LogError($"Inner Exception: {ex.InnerException.Message}");
        }
    }
}

// Configure routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Additional routes for common pages
app.MapControllerRoute(
    name: "login",
    pattern: "login",
    defaults: new { controller = "Home", action = "Index" });

app.MapControllerRoute(
    name: "dashboard",
    pattern: "dashboard",
    defaults: new { controller = "Home", action = "Dashboard" });

app.MapControllerRoute(
    name: "mytasks",
    pattern: "mytasks",
    defaults: new { controller = "Task", action = "MyTasks" });

app.MapControllerRoute(
    name: "timeentries",
    pattern: "timeentries",
    defaults: new { controller = "TimeEntry", action = "Index" });

// Log startup information
var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
var programLogger = loggerFactory.CreateLogger<Program>();

programLogger.LogInformation("=========================================");
programLogger.LogInformation("🚀 Time Management System Starting...");
programLogger.LogInformation($"📅 {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
programLogger.LogInformation($"🌍 Environment: {app.Environment.EnvironmentName}");
programLogger.LogInformation($"🔗 HTTPS URL: https://localhost:7230");
programLogger.LogInformation($"🔗 HTTP URL:  http://localhost:5056");
programLogger.LogInformation("=========================================");

app.Run();