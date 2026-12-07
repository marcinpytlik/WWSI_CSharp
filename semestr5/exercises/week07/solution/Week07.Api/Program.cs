using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var issuer = builder.Configuration["Jwt:Issuer"] ?? "WWSI.Week07";
var audience = builder.Configuration["Jwt:Audience"] ?? "WWSI.Students";
var secret = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Set Jwt:Key using user-secrets.");
var keyBytes = Convert.FromBase64String(secret);
if (keyBytes.Length < 32) throw new InvalidOperationException("JWT key must contain at least 32 random bytes.");
var key = new SymmetricSecurityKey(keyBytes);
builder.Services.AddSingleton<UserStore>();
builder.Services.AddSingleton<IPasswordHasher<LabUser>, PasswordHasher<LabUser>>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new()
    {
        ValidateIssuer = true, ValidIssuer = issuer,
        ValidateAudience = true, ValidAudience = audience,
        ValidateLifetime = true, RequireExpirationTime = true,
        ValidateIssuerSigningKey = true, IssuerSigningKey = key,
        RequireSignedTokens = true,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ClockSkew = TimeSpan.Zero,
        NameClaimType = JwtRegisteredClaimNames.Sub,
        RoleClaimType = "role"
    };
});
builder.Services.AddAuthorization(options => options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin")));
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

// Optional administrator for local exercises; never accept a role from registration.
if (app.Environment.IsDevelopment() && builder.Configuration["Lab:AdminPassword"] is { Length: >= 12 } adminPassword)
{
    var admin = new LabUser("admin@example.test", "Admin");
    admin.PasswordHash = app.Services.GetRequiredService<IPasswordHasher<LabUser>>().HashPassword(admin, adminPassword);
    app.Services.GetRequiredService<UserStore>().Add(admin);
}
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();

app.MapPost("/register", IResult (RegisterRequest request, UserStore store, IPasswordHasher<LabUser> hasher) =>
{
    if (string.IsNullOrWhiteSpace(request.Email) || request.Email.Length > 254 ||
        !System.Net.Mail.MailAddress.TryCreate(request.Email.Trim(), out var address) ||
        address.Address != request.Email.Trim() ||
        request.Password is not { Length: >= 12 and <= 128 })
        return Results.BadRequest(new { error = "Valid email and password of 12–128 characters required." });
    var email = request.Email.Trim();
    if (email.Equals("admin@example.test", StringComparison.OrdinalIgnoreCase)) return Results.Conflict();
    var user = new LabUser(email, "User");
    user.PasswordHash = hasher.HashPassword(user, request.Password);
    if (!store.Add(user)) return Results.Conflict();
    return Results.Created("/me", new { user.Id, user.Email, user.Role });
}).AllowAnonymous();

app.MapPost("/login", IResult (LoginRequest request, UserStore store, IPasswordHasher<LabUser> hasher) =>
{
    if (string.IsNullOrWhiteSpace(request.Email) || request.Password is not { Length: >= 1 and <= 128 })
        return Results.Unauthorized();
    var user = store.Find(request.Email.Trim());
    if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        return Results.Unauthorized();
    var now = DateTime.UtcNow;
    var token = new JwtSecurityToken(issuer, audience,
        [new(JwtRegisteredClaimNames.Sub, user.Id.ToString()), new("role", user.Role), new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())],
        now, now.AddMinutes(15), new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
    return Results.Ok(new { accessToken = new JwtSecurityTokenHandler().WriteToken(token), tokenType = "Bearer", expiresIn = 900 });
}).AllowAnonymous();

app.MapGet("/me", (ClaimsPrincipal principal) => Results.Ok(new
{
    id = principal.FindFirstValue(JwtRegisteredClaimNames.Sub),
    role = principal.FindFirstValue("role")
})).RequireAuthorization();

app.MapDelete("/users/{email}", IResult (string email, UserStore store) =>
{
    if (email.Equals("admin@example.test", StringComparison.OrdinalIgnoreCase)) return Results.BadRequest();
    return store.Remove(email) ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization("AdminOnly");
app.Run();
