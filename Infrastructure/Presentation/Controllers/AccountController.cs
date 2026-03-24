using AutoMapper;
using DomainLayer.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared;
using Shared.DataTransferObject.IdentityAddress;
using Shared.DataTransferObject.UserDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class AccountController :ControllerBase
	{
		private readonly UserManager<AppUser> _userManager;
		private readonly SignInManager<AppUser> _signInManager;
		private readonly IAuthService _authService;
		private readonly IMapper mapper;

		public AccountController(UserManager<AppUser> userManager ,SignInManager<AppUser> signInManager ,IAuthService authService,IMapper mapper )
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_authService = authService;
			this.mapper = mapper;
		}
		

		#region Register
		[HttpPost("Register")]
		public async Task<ActionResult<UserDto>> Register(RegisterDto model)
		{
			if(CheckEmailExist(model.Email).Result.Value) return BadRequest("Email Already Exist");
			var User = new AppUser()
			{
				DisplayName = model.DisplayName,
				Email = model.Email,
				UserName = model.Email.Split("@")[0],
				PhoneNumber = model.PhoneNumber
			};
			var Result = await _userManager.CreateAsync(User, model.Password);
			if (!Result.Succeeded) return BadRequest("Creation Failed");
			var ReturnedUser = new UserDto()
			{
				Email = User.Email,
				DisplayName = User.DisplayName,
				Token = await _authService.CreateTokenAsync(User, _userManager)

			};
			return Ok(ReturnedUser);
		}
		#endregion

		#region Login
		[HttpPost("login")]
		public async Task<ActionResult<UserDto>> Login(LoginDto model)
		{
			var user = await _userManager.FindByEmailAsync(model.Email);
			if (user == null) return Unauthorized("Email Not Valid");
			var Result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
			if (Result.Succeeded is false) return Unauthorized("Password Not Valid");
			return Ok(new UserDto()
			{
				DisplayName = model.Email,
				Email = model.Email,
				Token = await _authService.CreateTokenAsync(user,_userManager)
			});


		}
		#endregion
		#region Get Current User
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpGet]
		public async Task<ActionResult<UserDto>> GetCurrentUser()
		{
			var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
			var user = await _userManager.FindByEmailAsync(email);
			return Ok(new UserDto()
			{
				DisplayName = user.DisplayName ?? string.Empty,
				Email = user.Email ?? string.Empty,
				Token = await _authService.CreateTokenAsync(user, _userManager)
			});
		}

		#endregion
		#region GetUserAddress
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpGet("address")]
		public async Task<ActionResult<IdentityAddress>> GetUserAddress()
		{
			
			var user = await _userManager.FindUserWithAddressByEmailAsync(User);
			return Ok(user.Address);
		}
		#endregion
		#region Update User Address
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPut("address")]
		public async Task<ActionResult<IdentityAddress>> UpdateAddress(AddressDto addressDto)
		{
			var UpdatedAddress = mapper.Map<IdentityAddress>(addressDto);
			var user = await _userManager.FindUserWithAddressByEmailAsync(User);
			UpdatedAddress.Id = user.Address.Id;
			user.Address = UpdatedAddress;
			var Result = await _userManager.UpdateAsync(user);
			if (!Result.Succeeded) return BadRequest("Update Failed");
			return Ok(addressDto);
		}
		#endregion
		#region Check If Email Exist
		[HttpPost]
		public async Task<ActionResult<bool>> CheckEmailExist(string email)
		{
			return await _userManager.FindByEmailAsync(email) is not null;
		} 
		#endregion
	}
}
