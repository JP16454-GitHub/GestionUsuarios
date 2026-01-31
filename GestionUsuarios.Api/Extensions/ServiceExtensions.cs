using GestionUsuarios.Application.Interfaces;
using GestionUsuarios.Application.Services;
using GestionUsuarios.Infrastructure.Data;
using GestionUsuarios.Infrastructure.Repositories.Implementations;
using GestionUsuarios.Infrastructure.Repositories.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace GestionUsuarios.Api.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Database
            //services.AddDbContext<ApplicationDbContext>(options =>
            //    options.UseSqlServer(configuration.GetConnectionString("CadenaSql")));

            // Repositories
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IRolRepository, RolRepository>();
            services.AddScoped<IMenuRepository, MenuRepository>();

            // Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IRolService, RolService>();
            services.AddScoped<IMenuService, MenuService>();
            
            // JWT Authentication         
            var key = Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidAudience = configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"])
                        ),

                        RoleClaimType = ClaimTypes.Role,
                        NameClaimType = ClaimTypes.Name,
                        ClockSkew = TimeSpan.Zero
                    };

                    // 🔥 ESTO ES LA CLAVE
                    options.Events = new JwtBearerEvents
                    {
     

                        OnAuthenticationFailed = context =>
                        {
                            var rawToken = context.Request.Headers["Authorization"].ToString();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("JWT ERROR REAL:");
                            Console.WriteLine($"LONGITUD DEL HEADER: {rawToken.Length}");
                            // Esto te mostrará si hay algo raro antes del 'eyJ'
                            Console.WriteLine($"COMIENZO DEL HEADER: '{rawToken.Substring(0, Math.Min(20, rawToken.Length))}'");
                            Console.WriteLine("ERROR: " + context.Exception.Message);
                            // Si el problema es la firma (Signature)
                            if (context.Exception.InnerException != null)
                            {
                                Console.WriteLine($"Inner Exception: {context.Exception.InnerException.Message}");
                            }
                            Console.ResetColor();
                            return Task.CompletedTask;
                        }


                    };



                });
            
            services.AddAuthorization();
        }
    }
}