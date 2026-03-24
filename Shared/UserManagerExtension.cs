using DomainLayer.Models.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace Shared
{
	public static class UserManagerExtension
	{
		public static async Task<AppUser> FindUserWithAddressByEmailAsync(this UserManager<AppUser> userManager , ClaimsPrincipal User)
		{
			var email = User.FindFirstValue(ClaimTypes.Email);
			var user =   userManager.Users.Include(u => u.Address).FirstOrDefault(u=>u.NormalizedEmail == email.ToUpper());
			return user;
		}
	}
}
