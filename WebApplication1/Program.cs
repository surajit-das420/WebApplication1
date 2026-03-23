using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// CORS (important for JS)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// MySQL
object value = builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));
var app = builder.Build();
app.UseDefaultFiles();  // loads index.html
app.UseStaticFiles();   // serve files

app.UseCors();


// ✅ SEND MESSAGE
app.MapPost("/send", async (AppDbContext db, Message msg) =>
{
     try{   msg.CreatedAt = DateTime.UtcNow; 
    db.Messages.Add(msg);
    await db.SaveChangesAsync();
    return Results.Ok(msg);
     }
    catch (Exception ex)
    {
        return Results.BadRequest(ex.Message);  // 👈 SEE REAL ERROR
    }
});

// ✅ GET ALL MESSAGES


app.MapGet("/messages", async (AppDbContext db) =>
{
    return await db.Messages
        .OrderBy(m => m.CreatedAt)
        .ToListAsync();
});

app.Run();