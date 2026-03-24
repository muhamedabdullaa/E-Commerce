using Microsoft.Extensions.DependencyInjection;
using DomainLayer.Contracts;
using Microsoft.EntityFrameworkCore;

using Persistence;
using Persistence.Data;
using Persistence.Repositories;
using ServiceLayer.MappingProfiles;
using ServiceAbstraction;
using ServiceLayer;
using E_Commerce.Web.CustomMiddleWares;
using StackExchange.Redis;
using Microsoft.AspNetCore.Identity;
using DomainLayer.Models.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Newtonsoft.Json;


namespace E_Commerce.Web
{
	public class Program
	{
		public static async Task Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.

			#region Services
			builder.Services.AddControllers().AddNewtonsoftJson(options =>
			{
				options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
			});
			// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();
			builder.Services.AddDbContext<StoreDbContext>(options =>
			{
				options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
			});
			builder.Services.AddDbContext<AppIdentityDbContext>(options =>
			{
				options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
			});
			builder.Services.AddSingleton<IResponseCacheService, ResponseCacheService>();
			builder.Services.AddScoped<IDataSeeding, DataSeeding>();
			builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
			builder.Services.AddScoped<IPayementService, PaymentService>();
			builder.Services.AddAutoMapper(typeof(ServiceLayer.AssemblyRefrence).Assembly);
			builder.Services.AddScoped<IServiceManager, ServiceManager>();
			builder.Services.AddScoped<IBasketRepository, BasketRepository>();
			builder.Services.AddScoped(typeof(IAuthService), typeof(AuthService));
			builder.Services.AddSingleton<IConnectionMultiplexer>((_) =>
			{
				return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnectionString"));

			});
			builder.Services.AddAuthentication();//userManager - SignInManager - RoleManager
			builder.Services.AddAuthentication().AddJwtBearer("Bearer" ,options =>
			{
				options.TokenValidationParameters = new TokenValidationParameters()
				{
					ValidateIssuer = true,
					ValidIssuer = builder.Configuration["JWT:ValidIssure"],
					ValidateAudience = true,
					ValidAudience = builder.Configuration["JWT:ValidAudience"],
					ValidateLifetime = true,
					ClockSkew = TimeSpan.Zero,
					ValidateIssuerSigningKey = true,
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:AuthKey"] ?? string.Empty))
				};
			});
			builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
			{
				options.Password.RequiredUniqueChars = 1;
				options.Password.RequireDigit = true;
			}).AddEntityFrameworkStores<AppIdentityDbContext>();
			#endregion


			var app = builder.Build();

			#region DataSeeding
			using (var scope = app.Services.CreateScope())
			{
				var services = scope.ServiceProvider;


				var dataSeeder = services.GetRequiredService<IDataSeeding>();

				var identityContext = services.GetRequiredService<AppIdentityDbContext>();
				await identityContext.Database.MigrateAsync();
				

	
				var userManager = services.GetRequiredService<UserManager<AppUser>>();
				await AppIdentityDbContextSeed.SeedAsync(userManager);
				//var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

				await dataSeeder.DataSeedAsync();
				//await AppIdentityDbContextSeed.SeedUserAsync(userManager, roleManager);

				//}

				//using var scope = app.Services.CreateScope();

				//	var services = scope.ServiceProvider;
				//	try
				//	{
				//		var dbContext = services.GetRequiredService<AppIdentityDbContext>();
				//		var userManager = services.GetRequiredService<UserManager<AppUser>>();
				//		var dataSeeder = services.GetRequiredService<IDataSeeding>();

				//		// 1. Run Migrations
				//		await dbContext.Database.MigrateAsync();

				//		// 2. Seed Users
				//		//await AppIdentityDbContextSeed.SeedUserAsync(userManager, dbContext);

				//		// 3. Seed Other Data
				//		await dataSeeder.DataSeedAsync();
				//	}
				//	catch (Exception ex)
				//	{
				//		var logger = services.GetRequiredService<ILogger<Program>>();
				//		logger.LogError(ex, "An error occurred while seeding the database.");
				//	}




				#endregion

				app.UseMiddleware<CustomExceptionMiddleWare>();
				// Configure the HTTP request pipeline.
				if (app.Environment.IsDevelopment())
				{
					app.UseSwagger();
					app.UseSwaggerUI();
				}

				app.UseHttpsRedirection();

				app.UseAuthorization();


				app.MapControllers();

				app.Run();
			}
		}
	}
}
