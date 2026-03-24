using DomainLayer.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
	public class AuthService : IAuthService
	{
		private readonly IConfiguration _configuration;

		public AuthService(IConfiguration configuration)
		{
			_configuration = configuration;
		}
		public async Task<string> CreateTokenAsync(AppUser user, UserManager<AppUser> userManager)
		{
			//Private Claims
			var authClaims = new List<Claim>()
			{
				new Claim(ClaimTypes.Name,user.DisplayName),
				new Claim(ClaimTypes.Email,user.Email)

			};
			var userRoles = await userManager.GetRolesAsync(user);
			foreach(var role in userRoles)
			{
				authClaims.Add(new Claim(ClaimTypes.Role,role));
			}
			var authKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:AuthKey"] ?? string.Empty));
			var Token = new JwtSecurityToken(
				audience : _configuration["JWT:ValidAudience"],
				issuer : _configuration["JWT:ValidIssure"],
				expires : DateTime.Now.AddDays(double.Parse(_configuration["JWT:DurationsInDays"] ?? "0")),
				claims : authClaims,
				signingCredentials : new SigningCredentials(authKey,SecurityAlgorithms.HmacSha256Signature)
			
				);
			return new JwtSecurityTokenHandler().WriteToken(Token);
			
		}
	}
}
