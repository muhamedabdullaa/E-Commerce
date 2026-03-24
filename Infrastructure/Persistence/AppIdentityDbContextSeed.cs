using DomainLayer.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
	public static class AppIdentityDbContextSeed
	{
		public static async Task SeedAsync(UserManager<AppUser> userManager)
		{
			if (!userManager.Users.Any())
			{
				var User = new AppUser()
				{
					DisplayName = "Muhamed",
					Email = "mo@gmail.com",
					UserName = "MohamedAbdallah",
					PhoneNumber = "0123456789"

				};
				await userManager.CreateAsync(User,"P@ssw0rd");
			}


		}
	}
}
