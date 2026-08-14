using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using payyadevara.Data;
using payyadevara.Middleware;
using payyadevara.Models;
using payyadevara.Repositories;
using payyadevara.Services;

namespace payyadevara;

public partial class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Online Shopping API",
                Version = "v1"
            });

            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description =
                        "Enter the JWT token returned by the login endpoint."
                });

            options.AddSecurityRequirement(
                document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        "Bearer",
                        document)] = []
                });
        });

        builder.Services.AddDbContext<ProjectContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DBcon")));

        builder.Services.AddAutoMapper(
            _ => { },
            typeof(ProjectProfile).Assembly);

        builder.Services.AddScoped<
            IPasswordHasher<Users>,
            PasswordHasher<Users>>();

        builder.Services.AddScoped<
            IUsersRepository,
            UsersRepository>();

        builder.Services.AddScoped<
            ICategoriesRepository,
            CategoriesRepository>();

        builder.Services.AddScoped<
            IProductsRepository,
            ProductsRepository>();

        builder.Services.AddScoped<
            ICartItemsRepository,
            CartItemsRepository>();

        builder.Services.AddScoped<
            IOrdersRepository,
            OrdersRepository>();

        builder.Services.AddScoped<
            IOrderDetailsRepository,
            OrderDetailsRepository>();

        builder.Services.AddScoped<
            IUsersService,
            UsersService>();

        builder.Services.AddScoped<
            ICategoriesService,
            CategoriesService>();

        builder.Services.AddScoped<
            IProductsService,
            ProductsService>();

        builder.Services.AddScoped<
            ICartItemsService,
            CartItemsService>();

        builder.Services.AddScoped<
            IOrdersService,
            OrdersService>();

        builder.Services.AddScoped<
            IOrderDetailsService,
            OrderDetailsService>();

        var jwtKey = builder.Configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Jwt:Key is not configured.");

        builder.Services
            .AddAuthentication(
                JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer =
                            builder.Configuration["Jwt:Issuer"],

                        ValidAudience =
                            builder.Configuration["Jwt:Audience"],

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(jwtKey))
                    };
            });

        builder.Services.AddAuthorization();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}