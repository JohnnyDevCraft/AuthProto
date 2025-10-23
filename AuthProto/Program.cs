using System.Security.Claims;
using AuthProto.DataAccess;
using AuthProto.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication().AddBearerToken(IdentityConstants.BearerScheme);
builder.Services.AddAuthorizationBuilder();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite("DataSource=TestDb.db");
});

builder.Services.AddIdentityCore<AppUser>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddApiEndpoints();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
            .WithTheme(ScalarTheme.Laserwave)
            .WithTitle("Test Api")
            .AddPreferredSecuritySchemes("BearerAuth")
            .AddHttpAuthentication("BearerAuth", opt =>
            {
                opt.Token = "Set Me";
            });


    });
}

app.UseHttpsRedirection();
app.MapIdentityApi<AppUser>();

app.MapGet("test/no-auth", (ClaimsPrincipal user) => Results.Ok($"No auth, email: {user.Identity?.Name}"));
app.MapGet("test/auth", (ClaimsPrincipal user) => Results.Ok($"Auth, email: {user.Identity?.Name}"))
    .RequireAuthorization();

app.Run();

