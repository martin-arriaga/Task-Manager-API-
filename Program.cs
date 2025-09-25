
using TaskManagerAPI.Data;
using Microsoft.EntityFrameworkCore;

// builder object sets up my app 
// Loads settings *appsettings.json 
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

/*
* Dependency Injection DI Tells ASP.NET core 
* whenever something needs TaskDbContext, give it an instance configured to use SQlite with the 
* connection string from *appsettings.json
*
*/
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<TaskDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
/*
* AddControllers enables API Controllers, handles http requests. thinl GET/POST
* Swagger API documentation and UI 
* UseAuthorization -> checks if requests are authorized
* MapControllers -> Connects my controllers to routes so [HttpGet] methods respond to incoming 
* requests 
*/

var app = builder.Build();
//app.UseDefaultFiles(); // serve index.html by default
//app.UseStaticFiles();
app.UseCors("AllowAll");
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthorization();
app.MapControllers();
//app.MapFallbackToFile("index.html");
app.Run();





