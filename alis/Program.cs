using alis.Application.Services;
using alis.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==================
// Настройка DbContext
// ==================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        o => o.UseNetTopologySuite()   // ✅ чтобы работали Point, Polygon и т.п.
    ));

// ==================
// Регистрация сервисов
// ==================
builder.Services.AddScoped<AccService>();
builder.Services.AddScoped<CoordsService>();

// ==================
// CORS - разрешаем запросы с твоего HTML/JS
// ==================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost", policy =>
    {
        policy.WithOrigins("http://localhost:5078") // HTML/JS источник
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ==================
// Контроллеры и Swagger
// ==================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==================
// JWT (если используешь)
// ==================
// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// })
// .AddJwtBearer(options =>
// {
//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuer = false,
//         ValidateAudience = false,
//         ValidateLifetime = true,
//         ValidateIssuerSigningKey = true,
//         IssuerSigningKey = new SymmetricSecurityKey(
//             System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
//     };
// });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ==================
// Включаем CORS
// ==================
app.UseCors("AllowLocalhost");

// app.UseAuthentication(); // включай, если JWT используешь
// app.UseAuthorization();

app.MapControllers();

app.Run();