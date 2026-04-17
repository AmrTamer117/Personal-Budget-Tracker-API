using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Personal_Budget_Tracker_Api.Cache;
using Personal_Budget_Tracker_Api.Entity;
using Personal_Budget_Tracker_Api.Repository;
using Personal_Budget_Tracker_Api.Services;
using StackExchange.Redis;
using Personal_Budget_Tracker_Api.Custom_Middleware;
using System.Text;
using System.Text.Json;
namespace Personal_Budget_Tracker_Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
           var builder = WebApplication.CreateBuilder(args);
           var options = builder.Configuration.GetConnectionString("Redis");

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddDbContext<DBContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("context"));
            });
            builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
            builder.Services.AddScoped<ITransactionService, TransactionService>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IAuthService,AuthService>();
            builder.Services.AddScoped<ICacheService, CacheService>();
            builder.Services.AddScoped<IBillOcrService, BillOcrService>();

             
            builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(options));
            builder.Services.AddSingleton(new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                
            });

            builder.Services.AddTransient<LogoutCheckMiddleware>();

            builder.Services.AddValidatorsFromAssemblyContaining<Program>(includeInternalTypes:true);
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("App Policy", policy =>
                {
                    policy.WithOrigins(builder.Configuration["AppSettings:audience"]).AllowAnyHeader().AllowAnyMethod();

                });
            });

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["AppSettings:issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["AppSettings:audience"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey (Encoding.UTF8.GetBytes(builder.Configuration["AppSettings:Key"]))
        



                };
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.MapOpenApi();
               
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseMiddleware<LogoutCheckMiddleware>();

            app.UseAuthorization();

            app.UseCors("App Policy");

            app.MapControllers();

            app.Run();
        }
    }
}
