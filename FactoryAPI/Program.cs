using System.IdentityModel.Tokens.Jwt;
using System.Runtime.InteropServices;
using System.Security.Claims;
using FactoryAPI;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// политика cors - безопасность браузера
builder.Services.AddCors(o => o.AddPolicy("CorsPolicy", p => p.AllowAnyMethod()
.AllowCredentials().SetIsOriginAllowed(_ => true).AllowAnyHeader()));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//добавление сваггера
builder.Services.AddSwaggerGen();

// добавление связи с базой
builder.Services.AddDbContext<PostgresContext>(options => 
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//аутентификация
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer( o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = AuthOptions.ISSUER,
            ValidateAudience = true,
            ValidAudience = AuthOptions.AUDIENCE,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = AuthOptions.GetSymmetricSecurityKey()
        };
    });

var app = builder.Build();

app.UseStatusCodePages(async res =>
{
    var response = res.HttpContext.Response;
    if (response.HasStarted) return;

    response.ContentType = "application/json";
    var status = response.StatusCode;
    var message = status switch
    {
        400 => "Некорректный запрос",
        401 => "Требуется авторизация",
        403 => "Доступ запрещён",
        404 => "Ресурс не найден",
        405 => "Метод не поддерживается",
        409 => "Конфликт данных",
        _   => "Ошибка запроса"
    };

    await response.WriteAsJsonAsync(new { success = false, status, error = message });
});


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseCors("CorsPolicy");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();



//health check
app.MapGet("/", ()=>"Hello API");

// авторизация
app.MapPost("/api/login", async (User us, PostgresContext db) =>
{
    User? user = await db.Users.FirstOrDefaultAsync(p => p.Email == us.Email && 
        p.HashPassword == us.HashPassword);

    if (user == null || !user.Status) return Results.Unauthorized();

    var claims = new List<Claim> { new Claim(ClaimTypes.Email, us.Email) };
    var jwt = new JwtSecurityToken(
            issuer: AuthOptions.ISSUER,
            audience: AuthOptions.AUDIENCE,
            claims: claims,
            expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(10)),
            signingCredentials: new SigningCredentials(AuthOptions.GetSymmetricSecurityKey(), 
            SecurityAlgorithms.HmacSha256));

    var encoderJWT = new JwtSecurityTokenHandler().WriteToken(jwt);
    var role = user.IdRole is null ? null : await db.Roles.FindAsync(user.IdRole);
    var workshop = user.IdWorkshop is null ? null : await db.Workshops.FindAsync(user.IdWorkshop);
    var response = new
    {
        access_token = encoderJWT,
        email = user.Email,
        first_name = user.Name,
        middle_name = user.MiddleName,
        surname = user.Surname,
        role = role?.Name,
        workshop = workshop?.Name
    };
    return Results.Json(response);
});

app.Run();