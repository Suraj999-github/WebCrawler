using WebCrawler.Configuration;
using WebCrawler.Services;

var builder = WebApplication.CreateBuilder(args);
// Add MVC services
builder.Services.AddControllersWithViews();
// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure crawler settings
builder.Services.Configure<CrawlerSettings>(
    builder.Configuration.GetSection("CrawlerSettings"));

// Register crawler services
builder.Services.AddHttpClient<IWebCrawlerService, WebCrawlerService>();
builder.Services.AddSingleton<ICrawlQueue, CrawlQueue>();
builder.Services.AddSingleton<IUrlFilter, UrlFilter>();
builder.Services.AddMemoryCache();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=WebCrawler}/{action=Index}/{id?}");

app.Run();
app.Run();