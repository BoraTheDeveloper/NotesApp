using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;
using NotesApi.Repositories;
using NotesApi.Services;
using DotNetEnv;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// ============================================
// 1. ADD CONTROLLERS
// ============================================
builder.Services.AddControllers();

// ============================================
// 2. CONFIGURE DATABASE CONNECTION
// ============================================
// Register IDbConnection as Transient (new connection per request)
builder.Services.AddTransient<IDbConnection>(sp =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new SqlConnection(connectionString);
});

// ============================================
// 3. REGISTER REPOSITORIES (Data Access Layer)
// ============================================
// Scoped = one instance per HTTP request
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<INoteRepository, NoteRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();

// ============================================
// 4. REGISTER SERVICES (Business Logic Layer)
// ============================================
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<ICommentService, CommentService>();
// ============================================
// 5. CONFIGURE JWT AUTHENTICATION
// ============================================
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!))
    };

    // Read JWT from cookie instead of Authorization header
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            // Check if token exists in cookie
            if (context.Request.Cookies.ContainsKey("token"))
            {
                context.Token = context.Request.Cookies["token"];
            }
            return Task.CompletedTask;
        }
    };
});

// ============================================
// 6. ADD AUTHORIZATION
// ============================================
builder.Services.AddAuthorization();

// ============================================
// 7. CONFIGURE SWAGGER (API Documentation)
// ============================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ============================================
// 8. BUILD THE APPLICATION
// ============================================
var app = builder.Build();

// ============================================
// 9. CONFIGURE MIDDLEWARE PIPELINE
// ============================================
// Enable Swagger in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirect HTTP to HTTPS
// app.UseHttpsRedirection();

// IMPORTANT: Authentication must come BEFORE Authorization
app.UseAuthentication();  // Who are you? (validate JWT token)
app.UseAuthorization();   // What can you do? (check permissions)

// Map controllers to routes
app.MapControllers();

app.Run();
